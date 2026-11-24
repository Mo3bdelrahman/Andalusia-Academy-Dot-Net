namespace Session06.AbstractVsInterface.Logging;

// Shared code for loggers: the formatting is written once here.
public abstract class BaseLogger : ILogger
{
    public void Log(string level, string message) => Write($"{level.ToUpper(),-5} | {message}");

    // Each logger decides only where the line goes.
    protected abstract void Write(string line);
}

public class ConsoleLogger : BaseLogger
{
    protected override void Write(string line) => Console.WriteLine($"  console: {line}");
}

public class MemoryLogger : BaseLogger
{
    public List<string> Lines { get; } = new();

    protected override void Write(string line) => Lines.Add(line);
}
