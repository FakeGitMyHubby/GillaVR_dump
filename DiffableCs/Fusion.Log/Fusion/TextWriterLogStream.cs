namespace Fusion;

public class TextWriterLogStream : LogStream
{
	private StringBuilder _builder; //Field offset: 0x10
	private TextWriter _writer; //Field offset: 0x18
	private bool _disposeWriter; //Field offset: 0x20
	private string _prefix; //Field offset: 0x28

	public TextWriterLogStream(TextWriter writer, bool disposeWriter, string prefix = null) { }

	public override void Dispose() { }

	public override void Log(ILogSource source, string message) { }

	public override void Log(string message) { }

	public override void Log(ILogSource source, string message, Exception error) { }

	public override void Log(string message, Exception error) { }

	public override void Log(Exception error) { }

}

