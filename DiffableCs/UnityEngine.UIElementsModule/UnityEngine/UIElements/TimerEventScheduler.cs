namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
internal class TimerEventScheduler
{
	private readonly List<ScheduledItem> m_ScheduledItems; //Field offset: 0x10
	private bool m_TransactionMode; //Field offset: 0x18
	private readonly List<ScheduledItem> m_ScheduleTransactions; //Field offset: 0x20
	private readonly HashSet<ScheduledItem> m_UnscheduleTransactions; //Field offset: 0x28
	private int m_LastUpdatedIndex; //Field offset: 0x30
	private BaseVisualElementPanel panel; //Field offset: 0x38
	private long frameCount; //Field offset: 0x40

	public long FrameCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TimerEventScheduler(BaseVisualElementPanel p) { }

	public long get_FrameCount() { }

	private bool PrivateUnSchedule(ScheduledItem sItem) { }

	private bool RemovedScheduledItemAt(int index) { }

	public void Schedule(ScheduledItem item) { }

	public void set_FrameCount(long value) { }

	public void Unschedule(ScheduledItem item) { }

	public void UpdateScheduledEvents() { }

}

