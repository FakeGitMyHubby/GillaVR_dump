namespace System.Threading;

public static class Volatile
{
	private sealed class Scheduler
	{
		private static readonly Scheduler instance; //Field offset: 0x0
		private bool needReSort; //Field offset: 0x10
		private List<Timer> list; //Field offset: 0x18
		private long current_next_run; //Field offset: 0x20
		private ManualResetEvent changed; //Field offset: 0x28

		public static Scheduler Instance
		{
			 get { } //Length: 88
		}

		private static Scheduler() { }

		private Scheduler() { }

		private void Add(Timer timer) { }

		public void Change(Timer timer, long new_next_run) { }

		private void FireTimer(Timer timer) { }

		public static Scheduler get_Instance() { }

		private void InitScheduler() { }

		private void InternalRemove(Timer timer) { }

		public void Remove(Timer timer) { }

		private int RunSchedulerLoop() { }

		private void SchedulerThread() { }

		private static void TimerCB(object o) { }

		private void WakeupScheduler() { }

	}

	private struct VolatileBoolean
	{
		public bool Value; //Field offset: 0x0

	}

	private struct VolatileInt32
	{
		public int Value; //Field offset: 0x0

	}

	private struct VolatileIntPtr
	{
		public nint Value; //Field offset: 0x0

	}

	private struct VolatileUInt32
	{
		public uint Value; //Field offset: 0x0

	}


	public static bool Read(ref bool location) { }

	public static int Read(ref int location) { }

	public static nint Read(ref nint location) { }

	public static T Read(ref T location) { }

	public static void Write(ref bool location, bool value) { }

	public static void Write(ref int location, int value) { }

	public static void Write(ref uint location, uint value) { }

	public static void Write(ref T location, T value) { }

}

