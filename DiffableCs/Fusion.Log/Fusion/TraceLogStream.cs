namespace Fusion;

public sealed class TraceLogStream : PlayFabRequestEvent<ListPlayerCustomPropertiesRequest>
{
	public readonly LogStream InfoStream; //Field offset: 0x10
	public readonly LogStream WarnStream; //Field offset: 0x18
	public readonly LogStream ErrorStream; //Field offset: 0x20

	public TraceLogStream(LogStream innerStream, LogStream warnStream, LogStream errorStream) { }

	public void Dispose() { }

	public void Error(ILogSource source, string message) { }

	public void Error(string message) { }

	public void Error(Exception message) { }

	public void Exception(Exception message) { }

	public TraceLogStream If(bool condition) { }

	public void Info(ILogSource source, string message) { }

	public void Info(string message) { }

	public void Log(ILogSource source, string message) { }

	public void Log(string message) { }

	internal void Log(object message) { }

	public TraceLogStream Once(ref bool flag) { }

	public void Warn(ILogSource source, string message) { }

	public void Warn(string message) { }

}

