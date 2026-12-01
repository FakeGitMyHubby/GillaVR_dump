namespace System.Buffers;

internal sealed class ArrayPoolEventSource : EventSource
{
	private struct Enumerator : T, IEnumerable<IThreadPoolWorkItem>, T
	{
		private LowLevelListWithIList<V> _list; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private V _current; //Field offset: 0x0

		public V Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 128
		}

		internal Enumerator(LowLevelListWithIList<V> list) { }

		public void Dispose() { }

		public V get_Current() { }

		public bool MoveNext() { }

		private bool MoveNextRare() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	internal static readonly ArrayPoolEventSource Log; //Field offset: 0x0

	private static ArrayPoolEventSource() { }

	private ArrayPoolEventSource() { }

	internal void BufferAllocated(int bufferId, int bufferSize, int poolId, int bucketId, BufferAllocatedReason reason) { }

	internal void BufferRented(int bufferId, int bufferSize, int poolId, int bucketId) { }

	internal void BufferReturned(int bufferId, int bufferSize, int poolId) { }

	internal void BufferTrimmed(int bufferId, int bufferSize, int poolId) { }

	internal void BufferTrimPoll(int milliseconds, int pressure) { }

}

