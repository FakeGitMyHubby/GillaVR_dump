namespace System.Diagnostics;

public abstract class TraceListener : MarshalByRefObject, TValue
{
	private int indentLevel; //Field offset: 0x18
	private int indentSize; //Field offset: 0x1C
	private TraceOptions traceOptions; //Field offset: 0x20
	private bool needIndent; //Field offset: 0x24
	private string listenerName; //Field offset: 0x28
	private TraceFilter filter; //Field offset: 0x30

	[ComVisible(False)]
	public TraceFilter Filter
	{
		 get { } //Length: 8
	}

	public int IndentLevel
	{
		 set { } //Length: 24
	}

	public int IndentSize
	{
		 set { } //Length: 156
	}

	public virtual bool IsThreadSafe
	{
		 get { } //Length: 8
	}

	public virtual string Name
	{
		 get { } //Length: 80
	}

	protected bool NeedIndent
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[ComVisible(False)]
	public TraceOptions TraceOutputOptions
	{
		 get { } //Length: 8
	}

	protected TraceListener(string name) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual void Flush() { }

	public TraceFilter get_Filter() { }

	public virtual bool get_IsThreadSafe() { }

	public virtual string get_Name() { }

	protected bool get_NeedIndent() { }

	public TraceOptions get_TraceOutputOptions() { }

	internal bool IsEnabled(TraceOptions opts) { }

	public void set_IndentLevel(int value) { }

	public void set_IndentSize(int value) { }

	protected void set_NeedIndent(bool value) { }

	[ComVisible(False)]
	public virtual void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message) { }

	public abstract void Write(string message) { }

	private void WriteFooter(TraceEventCache eventCache) { }

	private void WriteHeader(string source, TraceEventType eventType, int id) { }

	protected virtual void WriteIndent() { }

	public abstract void WriteLine(string message) { }

}

