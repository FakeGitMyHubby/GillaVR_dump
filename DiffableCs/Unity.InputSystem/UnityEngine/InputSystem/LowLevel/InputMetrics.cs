namespace UnityEngine.InputSystem.LowLevel;

public struct InputMetrics
{
	private int <maxNumDevices>k__BackingField; //Field offset: 0x0
	private int <currentNumDevices>k__BackingField; //Field offset: 0x4
	private int <maxStateSizeInBytes>k__BackingField; //Field offset: 0x8
	private int <currentStateSizeInBytes>k__BackingField; //Field offset: 0xC
	private int <currentControlCount>k__BackingField; //Field offset: 0x10
	private int <currentLayoutCount>k__BackingField; //Field offset: 0x14
	private int <totalEventBytes>k__BackingField; //Field offset: 0x18
	private int <totalEventCount>k__BackingField; //Field offset: 0x1C
	private int <totalUpdateCount>k__BackingField; //Field offset: 0x20
	private double <totalEventProcessingTime>k__BackingField; //Field offset: 0x28
	private double <totalEventLagTime>k__BackingField; //Field offset: 0x30

	public float averageEventBytesPerFrame
	{
		 get { } //Length: 24
	}

	public double averageLagTimePerEvent
	{
		 get { } //Length: 20
	}

	public double averageProcessingTimePerEvent
	{
		 get { } //Length: 20
	}

	public int currentControlCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int currentLayoutCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int currentNumDevices
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int currentStateSizeInBytes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int maxNumDevices
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int maxStateSizeInBytes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int totalEventBytes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int totalEventCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public double totalEventLagTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public double totalEventProcessingTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int totalUpdateCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float get_averageEventBytesPerFrame() { }

	public double get_averageLagTimePerEvent() { }

	public double get_averageProcessingTimePerEvent() { }

	public int get_currentControlCount() { }

	public int get_currentLayoutCount() { }

	public int get_currentNumDevices() { }

	public int get_currentStateSizeInBytes() { }

	public int get_maxNumDevices() { }

	public int get_maxStateSizeInBytes() { }

	public int get_totalEventBytes() { }

	public int get_totalEventCount() { }

	public double get_totalEventLagTime() { }

	public double get_totalEventProcessingTime() { }

	public int get_totalUpdateCount() { }

	public void set_currentControlCount(int value) { }

	public void set_currentLayoutCount(int value) { }

	public void set_currentNumDevices(int value) { }

	public void set_currentStateSizeInBytes(int value) { }

	public void set_maxNumDevices(int value) { }

	public void set_maxStateSizeInBytes(int value) { }

	public void set_totalEventBytes(int value) { }

	public void set_totalEventCount(int value) { }

	public void set_totalEventLagTime(double value) { }

	public void set_totalEventProcessingTime(double value) { }

	public void set_totalUpdateCount(int value) { }

}

