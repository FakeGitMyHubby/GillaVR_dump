namespace Liv.Lck.Telemetry;

public class LckTelemetryEvent
{
	[UnmanagedFunctionPointer(2)]
	public delegate EchoCompletionCallback
	{

		public EchoCompletionCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(uint status, string outputPath, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(uint status, string outputPath) { }

	}

	[CompilerGenerated]
	private LckTelemetryEventType <EventType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<string, object> <Context>k__BackingField; //Field offset: 0x18

	public Dictionary<string, object> Context
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LckTelemetryEventType EventType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LckTelemetryEvent(LckTelemetryEventType eventType) { }

	public LckTelemetryEvent(LckTelemetryEventType eventType, Dictionary<string, object> context) { }

	[CompilerGenerated]
	public Dictionary<string, object> get_Context() { }

	[CompilerGenerated]
	public LckTelemetryEventType get_EventType() { }

	[CompilerGenerated]
	public void set_Context(Dictionary<string, object> value) { }

	[CompilerGenerated]
	public void set_EventType(LckTelemetryEventType value) { }

	public override string ToString() { }

}

