namespace System.Diagnostics.Tracing;

public class EventSource : T
{
	internal enum TraceFormat : int
	{
		Normal = null,
		TrailingNewLine = null,
		NoResourceLookup = null,
	}

	private string <Name>k__BackingField; //Field offset: 0x10

	private string Name
	{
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

	private void set_Name(string value) { }

	protected void WriteEvent(int eventId, object[] args) { }

	protected void WriteEvent(int eventId, long arg1, string arg2) { }

	protected void WriteEvent(int eventId, long arg1) { }

	protected void WriteEvent(int eventId, int arg1, int arg2, int arg3) { }

	protected void WriteEvent(int eventId) { }

	protected void WriteEvent(int eventId, string arg1) { }

	protected void WriteEvent(int eventId, int arg1) { }

	protected void WriteEvent(int eventId, string arg1, string arg2, string arg3) { }

	protected void WriteEvent(int eventId, int arg1, int arg2) { }

	protected void WriteEventCore(int eventId, int eventDataCount, EventData* data) { }

}

