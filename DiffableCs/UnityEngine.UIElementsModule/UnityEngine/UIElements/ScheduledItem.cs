namespace UnityEngine.UIElements;

internal abstract class ScheduledItem
{
	private struct TextureInfo
	{
		public Texture texture; //Field offset: 0x0
		public bool dynamic; //Field offset: 0x8
		public int refCount; //Field offset: 0xC

	}

	public static readonly Func<bool> OnceCondition; //Field offset: 0x0
	public static readonly Func<bool> ForeverCondition; //Field offset: 0x8
	public Func<bool> timerUpdateStopCondition; //Field offset: 0x10
	private long <startMs>k__BackingField; //Field offset: 0x18
	private long <delayMs>k__BackingField; //Field offset: 0x20
	private long <intervalMs>k__BackingField; //Field offset: 0x28
	private long <endTimeMs>k__BackingField; //Field offset: 0x30

	public long delayMs
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long endTimeMs
	{
		 get { } //Length: 8
	}

	public long intervalMs
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long startMs
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static ScheduledItem() { }

	public ScheduledItem(long startMs) { }

	public long get_delayMs() { }

	public long get_endTimeMs() { }

	public long get_intervalMs() { }

	public long get_startMs() { }

	internal virtual void OnItemUnscheduled() { }

	public abstract void PerformTimerUpdate(TimerState state) { }

	protected void ResetStartTime(long startMs) { }

	public void set_delayMs(long value) { }

	public void set_intervalMs(long value) { }

	public void set_startMs(long value) { }

	public virtual bool ShouldUnschedule() { }

}

