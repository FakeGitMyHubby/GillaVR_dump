namespace Liv.Lck.Telemetry;

public class LckTelemetryEvent
{
	public delegate EchoCompletionCallback
	{

		public EchoCompletionCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(uint status, string outputPath, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(uint status, string outputPath) { }

	}

	private LckTelemetryEventType <EventType>k__BackingField; //Field offset: 0x10
	private Dictionary<string, object> <Context>k__BackingField; //Field offset: 0x18

	public Dictionary<string, object> Context
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LckTelemetryEventType EventType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LckTelemetryEvent(LckTelemetryEventType eventType) { }

	public LckTelemetryEvent(LckTelemetryEventType eventType, Dictionary<string, object> context) { }

	public Dictionary<string, object> get_Context() { }

	public LckTelemetryEventType get_EventType() { }

	public void set_Context(Dictionary<string, object> value) { }

	public void set_EventType(LckTelemetryEventType value) { }

	public override string ToString() { }

}

