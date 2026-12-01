namespace Newtonsoft.Json.Serialization;

public class MemoryTraceWriter : T
{
	private readonly Queue<string> _traceMessages; //Field offset: 0x10
	private readonly object _lock; //Field offset: 0x18
	private TraceLevel <LevelFilter>k__BackingField; //Field offset: 0x20

	public TraceLevel LevelFilter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MemoryTraceWriter() { }

	public TraceLevel get_LevelFilter() { }

	public IEnumerable<string> GetTraceMessages() { }

	public void set_LevelFilter(TraceLevel value) { }

	public override string ToString() { }

	public void Trace(TraceLevel level, string message, Exception ex) { }

}

