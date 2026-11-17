namespace System.Diagnostics.Tracing;

public class EventSource : T
{
	internal enum TraceFormat : int
	{
		Normal = null,
		TrailingNewLine = null,
		NoResourceLookup = null,
	}

	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10

	private string Name
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected EventSource() { }

	public EventSource(string eventSourceName) { }

	internal EventSource(Guid eventSourceGuid, string eventSourceName) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public bool IsEnabled() { }

	public bool IsEnabled(EventLevel level, EventKeywords keywords) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	protected void WriteEvent(int eventId, string arg1, string arg2, string arg3) { }

	protected void WriteEvent(int eventId, int arg1) { }

	protected void WriteEvent(int eventId, string arg1) { }

	protected void WriteEvent(int eventId, int arg1, int arg2) { }

	protected void WriteEvent(int eventId, int arg1, int arg2, int arg3) { }

	protected void WriteEvent(int eventId, long arg1) { }

	protected void WriteEvent(int eventId, long arg1, string arg2) { }

	protected void WriteEvent(int eventId, object[] args) { }

	[CLSCompliant(False)]
	protected void WriteEventCore(int eventId, int eventDataCount, EventData* data) { }

}

