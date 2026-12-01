namespace Fusion;

public sealed class DebugLogStream : PlayFabRequestEvent<ListPartyQosServersRequest>
{
	public readonly LogStream InfoStream; //Field offset: 0x10

	public DebugLogStream(LogStream innerStream) { }

	public void Dispose() { }

	public void Error(ILogSource source, string message) { }

	public void Error(string message) { }

	public void Error(Exception message) { }

	public void Exception(Exception message) { }

	public DebugLogStream If(bool condition) { }

	public void Info(ILogSource source, string message) { }

	public void Info(string message) { }

	public void Log(ILogSource source, string message) { }

	public void Log(string message) { }

	internal void Log(object message) { }

	public DebugLogStream Once(ref bool flag) { }

	public void Warn(ILogSource source, string message) { }

	public void Warn(string message) { }

}

