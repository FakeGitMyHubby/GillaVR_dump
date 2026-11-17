namespace Fusion;

public class FilteringLogStream : LogStream
{
	private readonly string _filter; //Field offset: 0x10
	private readonly LogStream _actualLogStream; //Field offset: 0x18

	public FilteringLogStream(string filter, LogStream actualLogStream) { }

	public override void Log(string message) { }

	public override void Log(string message, Exception error) { }

	public override void Log(Exception error) { }

	public override void Log(ILogSource source, string message) { }

	public override void Log(ILogSource source, string message, Exception error) { }

}

