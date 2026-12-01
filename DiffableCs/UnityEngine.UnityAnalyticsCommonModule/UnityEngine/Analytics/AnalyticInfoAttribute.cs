namespace UnityEngine.Analytics;

public class AnalyticInfoAttribute : Attribute
{
	private readonly int <version>k__BackingField; //Field offset: 0x10
	private readonly string <vendorKey>k__BackingField; //Field offset: 0x18
	private readonly string <eventName>k__BackingField; //Field offset: 0x20
	private readonly int <maxEventsPerHour>k__BackingField; //Field offset: 0x28
	private readonly int <maxNumberOfElements>k__BackingField; //Field offset: 0x2C

	public AnalyticInfoAttribute(string eventName, string vendorKey = null, int version = null, int maxEventsPerHour = null, int maxNumberOfElements = null) { }

}

