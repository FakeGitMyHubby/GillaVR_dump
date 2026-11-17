namespace System.Timers;

[DefaultEvent("Elapsed")]
[DefaultProperty("Interval")]
public class Timer : Component, T
{
	private double interval; //Field offset: 0x28
	private bool enabled; //Field offset: 0x30
	private bool initializing; //Field offset: 0x31
	private bool delayedEnable; //Field offset: 0x32
	private ElapsedEventHandler onIntervalElapsed; //Field offset: 0x38
	private bool autoReset; //Field offset: 0x40
	private ISynchronizeInvoke synchronizingObject; //Field offset: 0x48
	private bool disposed; //Field offset: 0x50
	private Timer timer; //Field offset: 0x58
	private TimerCallback callback; //Field offset: 0x60
	private object cookie; //Field offset: 0x68

	[Category("Behavior")]
	[TimersDescription("Occurs when the Interval has elapsed.")]
	public event ElapsedEventHandler Elapsed
	{
		 add { } //Length: 144
		 remove { } //Length: 144
	}

	[Category("Behavior")]
	[DefaultValue(False)]
	[TimersDescription("Indicates whether the timer is enabled to fire events at a defined interval.")]
	public bool Enabled
	{
		 set { } //Length: 520
	}

	public override ISite Site
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	[Browsable(False)]
	[DefaultValue(null)]
	[TimersDescription("The object used to marshal the event handler calls issued when an interval has elapsed.")]
	public ISynchronizeInvoke SynchronizingObject
	{
		 get { } //Length: 424
	}

	public Timer() { }

	public Timer(double interval) { }

	public void add_Elapsed(ElapsedEventHandler value) { }

	public void BeginInit() { }

	private static int CalculateRoundedInterval(double interval, bool argumentCheck = null) { }

	public void Close() { }

	protected override void Dispose(bool disposing) { }

	public void EndInit() { }

	public override ISite get_Site() { }

	public ISynchronizeInvoke get_SynchronizingObject() { }

	private void MyTimerCallback(object state) { }

	public void remove_Elapsed(ElapsedEventHandler value) { }

	public void set_Enabled(bool value) { }

	public override void set_Site(ISite value) { }

	private void UpdateTimer() { }

}

