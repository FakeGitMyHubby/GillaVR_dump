namespace Fusion.Statistics;

public class LagCompensationStatisticsSnapshot
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <BVHMaxDeep>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <BVHNodesCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <HitboxesCount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private double <AddOnBufferTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private double <AddOnBVHTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private double <UpdateBVHTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private double <UpdateBufferTime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private double <AdvanceBufferTime>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private double <RefitBVHTime>k__BackingField; //Field offset: 0x48

	public double AddOnBufferTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public double AddOnBVHTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public double AdvanceBufferTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int BVHMaxDeep
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int BVHNodesCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int HitboxesCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public double RefitBVHTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public double TotalElapsedTime
	{
		 get { } //Length: 36
	}

	public double UpdateBufferTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public double UpdateBVHTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public LagCompensationStatisticsSnapshot() { }

	internal void ClearSnapshot() { }

	internal void CopyFromSnapshot(LagCompensationStatisticsSnapshot snapshot) { }

	[CompilerGenerated]
	public double get_AddOnBufferTime() { }

	[CompilerGenerated]
	public double get_AddOnBVHTime() { }

	[CompilerGenerated]
	public double get_AdvanceBufferTime() { }

	[CompilerGenerated]
	public int get_BVHMaxDeep() { }

	[CompilerGenerated]
	public int get_BVHNodesCount() { }

	[CompilerGenerated]
	public int get_HitboxesCount() { }

	[CompilerGenerated]
	public double get_RefitBVHTime() { }

	public double get_TotalElapsedTime() { }

	[CompilerGenerated]
	public double get_UpdateBufferTime() { }

	[CompilerGenerated]
	public double get_UpdateBVHTime() { }

	[CompilerGenerated]
	private void set_AddOnBufferTime(double value) { }

	[CompilerGenerated]
	private void set_AddOnBVHTime(double value) { }

	[CompilerGenerated]
	private void set_AdvanceBufferTime(double value) { }

	[CompilerGenerated]
	private void set_BVHMaxDeep(int value) { }

	[CompilerGenerated]
	private void set_BVHNodesCount(int value) { }

	[CompilerGenerated]
	private void set_HitboxesCount(int value) { }

	[CompilerGenerated]
	private void set_RefitBVHTime(double value) { }

	[CompilerGenerated]
	private void set_UpdateBufferTime(double value) { }

	[CompilerGenerated]
	private void set_UpdateBVHTime(double value) { }

	[Conditional("DEBUG")]
	internal void SetAddOnBufferTime(double value, bool overrideValue = null) { }

	[Conditional("DEBUG")]
	internal void SetAddOnBVHTime(double value, bool overrideValue = null) { }

	[Conditional("DEBUG")]
	internal void SetAdvanceBufferTime(double value, bool overrideValue = null) { }

	[Conditional("DEBUG")]
	internal void SetBVHMaxDeep(int value, bool overrideValue = null) { }

	[Conditional("DEBUG")]
	internal void SetBVHNodeCount(int value, bool overrideValue = null) { }

	[Conditional("DEBUG")]
	internal void SetHitboxesCount(int value, bool overrideValue = null) { }

	[Conditional("DEBUG")]
	internal void SetRefitBVHTime(double value, bool overrideValue = null) { }

	[Conditional("DEBUG")]
	internal void SetUpdateBufferTime(double value, bool overrideValue = null) { }

	[Conditional("DEBUG")]
	internal void SetUpdateBVHTime(double value, bool overrideValue = null) { }

}

