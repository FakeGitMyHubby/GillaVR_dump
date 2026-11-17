namespace Fusion;

public struct TickAccumulator
{
	private double _time; //Field offset: 0x0
	private double _scale; //Field offset: 0x8
	private int _ticks; //Field offset: 0x10
	private bool _running; //Field offset: 0x14

	public int Pending
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public double Remainder
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public bool Running
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public double TimeScale
	{
		[IsReadOnly]
		 get { } //Length: 8
		 set { } //Length: 100
	}

	public void AddTicks(int ticks) { }

	public void AddTime(double dt, double step, Nullable<int> maxTicks = null) { }

	public float Alpha(double step) { }

	public bool ConsumeTick(out bool last) { }

	[IsReadOnly]
	public int get_Pending() { }

	[IsReadOnly]
	public double get_Remainder() { }

	[IsReadOnly]
	public bool get_Running() { }

	[IsReadOnly]
	public double get_TimeScale() { }

	public void set_TimeScale(double value) { }

	public void Start() { }

	public static TickAccumulator StartNew() { }

	public void Stop() { }

}

