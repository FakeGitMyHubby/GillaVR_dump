namespace Oculus.Platform.Models;

public class SupplementaryMetric
{
	private ulong <ID>k__BackingField; //Field offset: 0x10
	private long <Metric>k__BackingField; //Field offset: 0x18

	public ulong ID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long Metric
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SupplementaryMetric() { }

	public ulong get_ID() { }

	public long get_Metric() { }

	public void set_ID(ulong value) { }

	public void set_Metric(long value) { }

	public string ToJson() { }

}

