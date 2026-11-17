namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
public class MemoryTraceWriter : BaseRenderFunc<RenderFragmentationOverlayPassData, UnsafeGraphContext>
{
	private readonly Queue<string> _traceMessages; //Field offset: 0x10
	private readonly object _lock; //Field offset: 0x18
	[CompilerGenerated]
	private TraceLevel <LevelFilter>k__BackingField; //Field offset: 0x20

	public TraceLevel LevelFilter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public MemoryTraceWriter() { }

	[CompilerGenerated]
	public TraceLevel get_LevelFilter() { }

	public IEnumerable<string> GetTraceMessages() { }

	[CompilerGenerated]
	public void set_LevelFilter(TraceLevel value) { }

	public override string ToString() { }

	public void Trace(TraceLevel level, string message, Exception ex) { }

}

