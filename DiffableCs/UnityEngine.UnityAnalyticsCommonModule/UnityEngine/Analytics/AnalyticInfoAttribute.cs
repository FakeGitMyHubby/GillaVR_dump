namespace UnityEngine.Analytics;

[AttributeUsage(12)]
[ExcludeFromDocs]
public class AnalyticInfoAttribute : Attribute
{
	[CompilerGenerated]
	private readonly int <version>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <vendorKey>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <eventName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <maxEventsPerHour>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <maxNumberOfElements>k__BackingField; //Field offset: 0x2C

	public AnalyticInfoAttribute(string eventName, string vendorKey = null, int version = null, int maxEventsPerHour = null, int maxNumberOfElements = null) { }

}

