namespace System.Collections.Concurrent;

public class ConcurrentBag`1 : IEquatable<T>, T, IEquatable<T>, T
{
	public class KeysCollection : IEquatable<T>, T
	{
		private NameObjectCollectionBase _coll; //Field offset: 0x10

		public int Count
		{
			 get { } //Length: 32
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 8
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 164
		}

		internal KeysCollection(NameObjectCollectionBase coll) { }

		internal KeysCollection() { }

		public int get_Count() { }

		public IEnumerator GetEnumerator() { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

	}

	private sealed class WorkStealingQueue
	{
		private int _headIndex; //Field offset: 0x0
		private int _tailIndex; //Field offset: 0x0
		private T[] _array; //Field offset: 0x0
		private int _mask; //Field offset: 0x0
		private int _addTakeCount; //Field offset: 0x0
		private int _stealCount; //Field offset: 0x0
		internal int _currentOp; //Field offset: 0x0
		internal bool _frozen; //Field offset: 0x0
		internal readonly WorkStealingQueue<T> _nextQueue; //Field offset: 0x0
		internal readonly int _ownerThreadId; //Field offset: 0x0

		internal int DangerousCount
		{
			 get { } //Length: 12
		}

		internal WorkStealingQueue(WorkStealingQueue<T> nextQueue) { }

		internal int DangerousCopyTo(T[] array, int arrayIndex) { }

		internal int get_DangerousCount() { }

		internal void LocalPush(T item, ref long emptyToNonEmptyListTransitionCount) { }

		internal bool TryLocalPop(out T result) { }

		internal bool TrySteal(out T result, bool take) { }

	}

	private readonly ThreadLocal<WorkStealingQueue<T>> _locals; //Field offset: 0x0
	private WorkStealingQueue<T> _workStealingQueues; //Field offset: 0x0
	private long _emptyToNonEmptyListTransitionCount; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 276
	}

	private int DangerousCount
	{
		 get { } //Length: 104
	}

	private object GlobalQueuesLock
	{
		 get { } //Length: 8
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 8
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 72
	}

	public ConcurrentBag`1() { }

	public void Add(T item) { }

	private int CopyFromEachQueueToArray(T[] array, int index) { }

	public void CopyTo(T[] array, int index) { }

	private WorkStealingQueue<T> CreateWorkStealingQueueForCurrentThread() { }

	private void FreezeBag(ref bool lockTaken) { }

	public int get_Count() { }

	private int get_DangerousCount() { }

	private object get_GlobalQueuesLock() { }

	private WorkStealingQueue<T> GetCurrentThreadWorkStealingQueue(bool forceCreate) { }

	public IEnumerator<T> GetEnumerator() { }

	private WorkStealingQueue<T> GetUnownedWorkStealingQueue() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public T[] ToArray() { }

	private bool TrySteal(out T result, bool take) { }

	private bool TryStealFromTo(WorkStealingQueue<T> startInclusive, WorkStealingQueue<T> endExclusive, out T result, bool take) { }

	public bool TryTake(out T result) { }

	private void UnfreezeBag(bool lockTaken) { }

}

