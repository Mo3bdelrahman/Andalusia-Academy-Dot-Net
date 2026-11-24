namespace Session06.AbstractVsInterface.Logging;

// What callers need: just "I can log".
public interface ILogger
{
    void Log(string level, string message);
}
