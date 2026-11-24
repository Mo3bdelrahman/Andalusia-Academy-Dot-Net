namespace Session06.CommonInterfaces.IO;

// IDisposable: "I hold something that must be released".
public class FileWriter : IDisposable
{
    private readonly StreamWriter _writer;
    private readonly string _name;

    public FileWriter(string path)
    {
        _writer = new StreamWriter(path);
        _name = Path.GetFileName(path);
        Console.WriteLine($"  open    {_name}");
    }

    public void Write(string text) => _writer.WriteLine(text);

    public void Dispose()
    {
        _writer.Dispose();   // flushes and closes the file
        Console.WriteLine($"  Dispose {_name} → file closed");
    }
}
