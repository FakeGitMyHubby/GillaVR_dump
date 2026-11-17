namespace Fusion;

[AttributeUsage(1)]
[Obsolete("No longer userd")]
public class DefaultHostProfilerAttribute : Attribute
{
	public readonly Type ProfilerType; //Field offset: 0x10

	public DefaultHostProfilerAttribute(Type profilerType) { }

}

