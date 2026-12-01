namespace Newtonsoft.Json.Serialization;

public class DiagnosticsTraceWriter : KeyValuePair<__Canon, Bounds>
{
	private TraceLevel <LevelFilter>k__BackingField; //Field offset: 0x10

	public TraceLevel LevelFilter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DiagnosticsTraceWriter() { }

	public TraceLevel get_LevelFilter() { }

	private TraceEventType GetTraceEventType(TraceLevel level) { }

	public void set_LevelFilter(TraceLevel value) { }

	public void Trace(TraceLevel level, string message, Exception ex) { }

}

