namespace System.Net;

internal class ScatterGatherBuffers
{
	private class ProxyEnumerator : T4, T, TEnumeratorValue
	{
		private ProxyChain m_Chain; //Field offset: 0x10
		private bool m_Finished; //Field offset: 0x18
		private int m_CurrentIndex; //Field offset: 0x1C
		private bool m_TriedDirect; //Field offset: 0x20

		public Uri Current
		{
			 get { } //Length: 184
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 4
		}

		internal ProxyEnumerator(ProxyChain chain) { }

		public void Dispose() { }

		public Uri get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private MemoryChunk headChunk; //Field offset: 0x10
	private MemoryChunk currentChunk; //Field offset: 0x18
	private int nextChunkLength; //Field offset: 0x20
	private int totalLength; //Field offset: 0x24
	private int chunkCount; //Field offset: 0x28

	private bool Empty
	{
		 get { } //Length: 32
	}

	internal int Length
	{
		 get { } //Length: 8
	}

	internal ScatterGatherBuffers() { }

	internal ScatterGatherBuffers(long totalSize) { }

	private MemoryChunk AllocateMemoryChunk(int newSize) { }

	private bool get_Empty() { }

	internal int get_Length() { }

	internal BufferOffsetSize[] GetBuffers() { }

	internal void Write(byte[] buffer, int offset, int count) { }

}

