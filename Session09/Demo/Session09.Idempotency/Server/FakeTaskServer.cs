namespace Session09.Idempotency.Server;

// A tiny in-memory "server". Each method returns the status code a real API would send (notes §4).
public class FakeTaskServer
{
    private readonly Dictionary<int, string> _tasks = new() { [1] = "Learn HTTP" };
    private readonly Dictionary<string, int> _seenKeys = [];    // Idempotency-Key → id created
    private int _nextId = 2;
    private int _priority = 1;

    public int Count => _tasks.Count;
    public string State => string.Join(", ", _tasks.OrderBy(t => t.Key).Select(t => $"{t.Key}:{t.Value}"));
    public int Priority => _priority;

    public int Get(int id) => _tasks.ContainsKey(id) ? 200 : 404;                 // safe: changes nothing

    public int Post(string title)                                                 // creates a NEW task every call
    {
        _tasks[_nextId++] = title;
        return 201;
    }

    public int PostWithKey(string key, string title)                              // POST made safe to retry
    {
        if (_seenKeys.ContainsKey(key))
        {
            return 201;                                                           // same answer, nothing new created
        }
        _seenKeys[key] = _nextId;
        return Post(title);
    }

    public int Put(int id, string title)                                          // sets the whole value
    {
        bool existed = _tasks.ContainsKey(id);
        _tasks[id] = title;
        return existed ? 200 : 201;
    }

    public int Delete(int id) => _tasks.Remove(id) ? 204 : 404;

    public int PatchSetPriority(int value)                                        // "set priority to 3"
    {
        _priority = value;
        return 200;
    }

    public int PatchAddPriority(int amount)                                       // "add 1 to priority"
    {
        _priority += amount;
        return 200;
    }
}
