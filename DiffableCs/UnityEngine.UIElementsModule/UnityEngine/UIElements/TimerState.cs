namespace UnityEngine.UIElements;

public struct TimerState : T2
{
	[CompilerGenerated]
	private long <start>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private long <now>k__BackingField; //Field offset: 0x8

	public long deltaTime
	{
		 get { } //Length: 12
	}

	public long now
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public long start
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(TimerState other) { }

	public long get_deltaTime() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_now() { }

	[CompilerGenerated]
	[IsReadOnly]
	public long get_start() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	public void set_now(long value) { }

	[CompilerGenerated]
	public void set_start(long value) { }

}

