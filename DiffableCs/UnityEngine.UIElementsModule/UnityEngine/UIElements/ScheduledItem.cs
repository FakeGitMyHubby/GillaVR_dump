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
	[CompilerGenerated]
	private long <startMs>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <delayMs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <intervalMs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private long <endTimeMs>k__BackingField; //Field offset: 0x30

	public long delayMs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public long endTimeMs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long intervalMs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public long startMs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static ScheduledItem() { }

	public ScheduledItem(long startMs) { }

	[CompilerGenerated]
	public long get_delayMs() { }

	[CompilerGenerated]
	public long get_endTimeMs() { }

	[CompilerGenerated]
	public long get_intervalMs() { }

	[CompilerGenerated]
	public long get_startMs() { }

	internal virtual void OnItemUnscheduled() { }

	public abstract void PerformTimerUpdate(TimerState state) { }

	protected void ResetStartTime(long startMs) { }

	[CompilerGenerated]
	public void set_delayMs(long value) { }

	[CompilerGenerated]
	public void set_intervalMs(long value) { }

	[CompilerGenerated]
	public void set_startMs(long value) { }

	public virtual bool ShouldUnschedule() { }

}

