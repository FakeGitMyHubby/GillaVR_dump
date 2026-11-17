namespace Fusion;

internal class Timeline
{
	public RingBuffer<TimelinePoint> Points; //Field offset: 0x10

	private bool _hasSinglePoint
	{
		 get { } //Length: 92
	}

	public bool IsEmpty
	{
		 get { } //Length: 80
	}

	public Timeline(int capacity) { }

	public void AddPoint(TimelinePoint point, double tickDeltaDouble, bool allowInactiveHandling = null) { }

	public void Clear() { }

	private bool get__hasSinglePoint() { }

	public bool get_IsEmpty() { }

	public InterpolationParams GetInterpolationParams(double time) { }

}

