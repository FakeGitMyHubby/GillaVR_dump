namespace Fusion;

[Obsolete]
public class ConsoleLogger : TextWriterLogger
{

	public ConsoleLogger() { }

	public override void Log(LogType logType, object message, in LogContext logContext) { }

	public override void LogException(Exception ex, in LogContext logContext) { }

}

