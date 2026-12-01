namespace Fusion.Statistics;

public class LagCompensationStatisticsSnapshot
{
	private int <BVHMaxDeep>k__BackingField; //Field offset: 0x10
	private int <BVHNodesCount>k__BackingField; //Field offset: 0x14
	private int <HitboxesCount>k__BackingField; //Field offset: 0x18
	private double <AddOnBufferTime>k__BackingField; //Field offset: 0x20
	private double <AddOnBVHTime>k__BackingField; //Field offset: 0x28
	private double <UpdateBVHTime>k__BackingField; //Field offset: 0x30
	private double <UpdateBufferTime>k__BackingField; //Field offset: 0x38
	private double <AdvanceBufferTime>k__BackingField; //Field offset: 0x40
	private double <RefitBVHTime>k__BackingField; //Field offset: 0x48

	public double AddOnBufferTime
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public double AddOnBVHTime
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public double AdvanceBufferTime
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int BVHMaxDeep
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int BVHNodesCount
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int HitboxesCount
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public double RefitBVHTime
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public double TotalElapsedTime
	{
		 get { } //Length: 36
	}

	public double UpdateBufferTime
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public double UpdateBVHTime
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LagCompensationStatisticsSnapshot() { }

	internal void ClearSnapshot() { }

	internal void CopyFromSnapshot(LagCompensationStatisticsSnapshot snapshot) { }

	public double get_AddOnBufferTime() { }

	public double get_AddOnBVHTime() { }

	public double get_AdvanceBufferTime() { }

	public int get_BVHMaxDeep() { }

	public int get_BVHNodesCount() { }

	public int get_HitboxesCount() { }

	public double get_RefitBVHTime() { }

	public double get_TotalElapsedTime() { }

	public double get_UpdateBufferTime() { }

	public double get_UpdateBVHTime() { }

	private void set_AddOnBufferTime(double value) { }

	private void set_AddOnBVHTime(double value) { }

	private void set_AdvanceBufferTime(double value) { }

	private void set_BVHMaxDeep(int value) { }

	private void set_BVHNodesCount(int value) { }

	private void set_HitboxesCount(int value) { }

	private void set_RefitBVHTime(double value) { }

	private void set_UpdateBufferTime(double value) { }

	private void set_UpdateBVHTime(double value) { }

	internal void SetAddOnBufferTime(double value, bool overrideValue = null) { }

	internal void SetAddOnBVHTime(double value, bool overrideValue = null) { }

	internal void SetAdvanceBufferTime(double value, bool overrideValue = null) { }

	internal void SetBVHMaxDeep(int value, bool overrideValue = null) { }

	internal void SetBVHNodeCount(int value, bool overrideValue = null) { }

	internal void SetHitboxesCount(int value, bool overrideValue = null) { }

	internal void SetRefitBVHTime(double value, bool overrideValue = null) { }

	internal void SetUpdateBufferTime(double value, bool overrideValue = null) { }

	internal void SetUpdateBVHTime(double value, bool overrideValue = null) { }

}

