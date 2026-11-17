namespace System.Buffers;

internal sealed class TlsOverPerCoreLockedStacksArrayPool`1
{
	private sealed class Bucket
	{
		internal readonly int _bufferLength; //Field offset: 0x0
		private readonly T[][] _buffers; //Field offset: 0x0
		private readonly int _poolId; //Field offset: 0x0
		private SpinLock _lock; //Field offset: 0x0
		private int _index; //Field offset: 0x0

		internal int Id
		{
			 get { } //Length: 24
		}

		internal Bucket(int bufferLength, int numberOfBuffers, int poolId) { }

		internal int get_Id() { }

		internal T[] Rent() { }

		internal void Return(T[] array) { }

	}

	private enum MemoryPressure : int
	{
		Low = null,
		Medium = null,
		High = null,
	}

	private sealed class PerCoreLockedStacks
	{
		private readonly LockedStack<T>[] _perCoreStacks; //Field offset: 0x0

		public PerCoreLockedStacks() { }

		public bool Trim(uint tickCount, int id, MemoryPressure<T> pressure, int[] bucketSizes) { }

		public T[] TryPop() { }

		public void TryPush(T[] array) { }

	}

	[ThreadStatic]
	private static T[][] t_tlsBuckets; //Field offset: 0xFFFFFFFF
	private static readonly bool s_trimBuffers; //Field offset: 0x0
	private static readonly ConditionalWeakTable<T[][], object> s_allTlsBuckets; //Field offset: 0x0
	private readonly int[] _bucketArraySizes; //Field offset: 0x0
	private readonly PerCoreLockedStacks<T>[] _buckets; //Field offset: 0x0
	private int _callbackCreated; //Field offset: 0x0

	private int Id
	{
		 get { } //Length: 24
	}

	private static TlsOverPerCoreLockedStacksArrayPool`1() { }

	public TlsOverPerCoreLockedStacksArrayPool`1() { }

	private PerCoreLockedStacks<T> CreatePerCoreLockedStacks(int bucketIndex) { }

	private static bool Gen2GcCallbackFunc(object target) { }

	private int get_Id() { }

	private static MemoryPressure<T> GetMemoryPressure() { }

	private static bool GetTrimBuffers() { }

	public override T[] Rent(int minimumLength) { }

	public override void Return(T[] array, bool clearArray = null) { }

	public bool Trim() { }

}

