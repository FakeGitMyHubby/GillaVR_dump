namespace Fusion;

public struct Timer
{
	private long _start; //Field offset: 0x0
	private long _elapsed; //Field offset: 0x8
	private byte _running; //Field offset: 0x10

	public double ElapsedInMilliseconds
	{
		[IsReadOnly]
		 get { } //Length: 208
	}

	public double ElapsedInSeconds
	{
		[IsReadOnly]
		 get { } //Length: 196
	}

	public long ElapsedInTicks
	{
		[IsReadOnly]
		 get { } //Length: 120
	}

	public bool IsRunning
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	[IsReadOnly]
	public double get_ElapsedInMilliseconds() { }

	[IsReadOnly]
	public double get_ElapsedInSeconds() { }

	[IsReadOnly]
	public long get_ElapsedInTicks() { }

	[IsReadOnly]
	public bool get_IsRunning() { }

	[IsReadOnly]
	private long GetDelta() { }

	public void Reset() { }

	public void Restart() { }

	public void Start() { }

	public static Timer StartNew() { }

	public void Stop() { }

}

