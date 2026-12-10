// Session 09 · Demo 2 · Safe & idempotent methods: what a retry does  (notes §4)
// Run: dotnet run --project Session09.Idempotency
// A "retry" = the client sends the same request again because the first response got lost (a timeout).

using Session09.Idempotency.Server;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ → in the Windows console

Console.WriteLine("=== Session 09 · Idempotency & Safety ===\n");

// ===== 4.1 Safe: GET changes nothing (notes §4.1) =====
Console.WriteLine("--- 4.1 GET is safe ---");
var server = new FakeTaskServer();
string before = server.State;
for (int i = 0; i < 3; i++) server.Get(1);
Console.WriteLine($"state before 3× GET   = {before}");
Console.WriteLine($"state after  3× GET   = {server.State}   ✅ unchanged");
Console.WriteLine();

// ===== 4.3 The POST retry problem (notes §4.3) =====
Console.WriteLine("--- 4.3 POST sent twice (timeout → retry) ---");
server = new FakeTaskServer();
int first = server.Post("Buy milk");          // the server saved it, but the response was lost…
int retry = server.Post("Buy milk");          // …so the client tries again
Console.WriteLine($"POST → {first}, retry → {retry}");
Console.WriteLine($"tasks now             = {server.State}   ❌ 2 copies of 'Buy milk'");
Console.WriteLine();

// ===== 4.3 PUT sent twice (notes §4.3) =====
Console.WriteLine("--- 4.3 PUT sent twice ---");
server = new FakeTaskServer();
first = server.Put(1, "Learn HTTP well");
retry = server.Put(1, "Learn HTTP well");
Console.WriteLine($"PUT → {first}, retry → {retry}");
Console.WriteLine($"tasks now             = {server.State}   ✅ same state as after one PUT");
Console.WriteLine();

// ===== 4.2 DELETE sent twice: idempotent, different status codes (notes §4.2) =====
Console.WriteLine("--- 4.2 DELETE sent twice ---");
server = new FakeTaskServer();
first = server.Delete(1);
retry = server.Delete(1);
Console.WriteLine($"DELETE → {first}, retry → {retry}");
Console.WriteLine($"tasks now             = (count {server.Count})   ✅ same state as after one DELETE");
Console.WriteLine("idempotent = same effect on the server, not the same status code");
Console.WriteLine();

// ===== 4.2 PATCH: it depends on what the patch says (notes §4.2) =====
Console.WriteLine("--- 4.2 PATCH sent twice ---");
server = new FakeTaskServer();
server.PatchSetPriority(3);
server.PatchSetPriority(3);
Console.WriteLine($"'set priority to 3' ×2 = {server.Priority}   ✅ happens to be idempotent");
server = new FakeTaskServer();
server.PatchAddPriority(1);
server.PatchAddPriority(1);
Console.WriteLine($"'add 1 to priority' ×2 = {server.Priority}   ❌ not idempotent (started at 1)");
Console.WriteLine("so HTTP can't PROMISE that PATCH is idempotent, and clients won't retry it");
Console.WriteLine();

// ===== 4.4 🆕 Making POST safe to retry: an Idempotency-Key (notes §4.4) =====
Console.WriteLine("--- 4.4 POST + Idempotency-Key ---");
server = new FakeTaskServer();
string key = Guid.NewGuid().ToString();       // the client makes ONE key per operation…
first = server.PostWithKey(key, "Buy milk");
retry = server.PostWithKey(key, "Buy milk");  // …and sends the same key on the retry
Console.WriteLine($"POST → {first}, retry → {retry}");
Console.WriteLine($"tasks now             = {server.State}   ✅ only one 'Buy milk'");

Console.WriteLine("\nDone. Next: Session09.StatusCodes");
