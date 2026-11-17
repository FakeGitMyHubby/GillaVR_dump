namespace System.Buffers;

[EventSource(Guid = "0866B2B8-5CEF-5DB9-2612-0C0FFD814A44", Name = "System.Buffers.ArrayPoolEventSource")]
internal sealed class ArrayPoolEventSource : EventSource
{
	private struct Enumerator : T, T, T
	{
		private LowLevelListWithIList<T> _list; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private T _current; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 128
		}

		internal Enumerator(LowLevelListWithIList<T> list) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		private bool MoveNextRare() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	internal static readonly ArrayPoolEventSource Log; //Field offset: 0x0

	private static ArrayPoolEventSource() { }

	private ArrayPoolEventSource() { }

	[Event(2, Level = 4)]
	internal void BufferAllocated(int bufferId, int bufferSize, int poolId, int bucketId, BufferAllocatedReason reason) { }

	[Event(1, Level = 5)]
	internal void BufferRented(int bufferId, int bufferSize, int poolId, int bucketId) { }

	[Event(3, Level = 5)]
	internal void BufferReturned(int bufferId, int bufferSize, int poolId) { }

	[Event(4, Level = 4)]
	internal void BufferTrimmed(int bufferId, int bufferSize, int poolId) { }

	[Event(5, Level = 4)]
	internal void BufferTrimPoll(int milliseconds, int pressure) { }

}

