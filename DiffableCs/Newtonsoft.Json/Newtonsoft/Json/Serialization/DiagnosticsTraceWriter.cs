namespace Newtonsoft.Json.Serialization;

public class DiagnosticsTraceWriter : T
{
	[CompilerGenerated]
	private TraceLevel <LevelFilter>k__BackingField; //Field offset: 0x10

	public TraceLevel LevelFilter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DiagnosticsTraceWriter() { }

	[CompilerGenerated]
	public TraceLevel get_LevelFilter() { }

	private TraceEventType GetTraceEventType(TraceLevel level) { }

	[CompilerGenerated]
	public void set_LevelFilter(TraceLevel value) { }

	[NullableContext(1)]
	public void Trace(TraceLevel level, string message, Exception ex) { }

}

