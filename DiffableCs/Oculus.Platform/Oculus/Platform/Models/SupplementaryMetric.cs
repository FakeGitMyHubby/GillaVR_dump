namespace Oculus.Platform.Models;

[Preserve]
public class SupplementaryMetric
{
	[CompilerGenerated]
	private ulong <ID>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <Metric>k__BackingField; //Field offset: 0x18

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("id")]
	[Preserve]
	public ulong ID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("metric")]
	[Preserve]
	public long Metric
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SupplementaryMetric() { }

	[CompilerGenerated]
	public ulong get_ID() { }

	[CompilerGenerated]
	public long get_Metric() { }

	[CompilerGenerated]
	public void set_ID(ulong value) { }

	[CompilerGenerated]
	public void set_Metric(long value) { }

	public string ToJson() { }

}

