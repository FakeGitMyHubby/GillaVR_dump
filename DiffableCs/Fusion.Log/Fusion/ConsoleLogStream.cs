namespace Fusion;

public class ConsoleLogStream : TextWriterLogStream
{
	private readonly ConsoleColor _color; //Field offset: 0x30

	public ConsoleLogStream(ConsoleColor color, string prefix = null) { }

	public override void Log(ILogSource source, string message) { }

	public override void Log(ILogSource source, string message, Exception error) { }

}

