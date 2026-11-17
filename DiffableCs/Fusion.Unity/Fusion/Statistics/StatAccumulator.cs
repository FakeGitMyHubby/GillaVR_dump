namespace Fusion.Statistics;

public struct StatAccumulator
{
	[CompilerGenerated]
	private float <Value>k__BackingField; //Field offset: 0x0
	public bool DisplayingPerSecond; //Field offset: 0x4
	private float _completedSecondSum; //Field offset: 0x8
	private float _currentSecondSum; //Field offset: 0xC
	private float _lastTimeStamp; //Field offset: 0x10

	public float LastTimeStamp
	{
		 get { } //Length: 8
	}

	public float Value
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public float ValuePerSecond
	{
		 get { } //Length: 8
	}

	public void Accumulate(float value) { }

	public float get_LastTimeStamp() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_Value() { }

	public float get_ValuePerSecond() { }

	[CompilerGenerated]
	private void set_Value(float value) { }

}

