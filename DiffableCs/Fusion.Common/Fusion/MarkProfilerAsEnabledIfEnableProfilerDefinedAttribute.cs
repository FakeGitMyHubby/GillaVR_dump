namespace Fusion;

[AttributeUsage(1)]
[Conditional("ENABLE_PROFILER")]
[Preserve]
public class MarkProfilerAsEnabledIfEnableProfilerDefinedAttribute : Attribute
{

	public MarkProfilerAsEnabledIfEnableProfilerDefinedAttribute() { }

}

