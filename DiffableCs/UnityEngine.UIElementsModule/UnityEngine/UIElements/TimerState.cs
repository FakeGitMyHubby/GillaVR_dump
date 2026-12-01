namespace UnityEngine.UIElements;

public struct TimerState : IEnumerator<TSource>
{
	private long <start>k__BackingField; //Field offset: 0x0
	private long <now>k__BackingField; //Field offset: 0x8

	public long deltaTime
	{
		 get { } //Length: 12
	}

	public long now
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long start
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(TimerState other) { }

	public long get_deltaTime() { }

	public long get_now() { }

	public long get_start() { }

	public override int GetHashCode() { }

	public void set_now(long value) { }

	public void set_start(long value) { }

}

