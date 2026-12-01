//Type is in global namespace

internal class RenderGraphCompilationCache
{
	private struct HashEntry`1
	{
		public int hash; //Field offset: 0x0
		public int lastFrameUsed; //Field offset: 0x0
		public TWebSocketReceiveResult compiledGraph; //Field offset: 0x0

	}

	private static SortComparer<HashEntry<CompilerContextData>> s_NativeEntryComparer; //Field offset: 0x0
	private const int k_CachedGraphCount = null; //Field offset: 0x0
	private static int s_Hash; //Field offset: 0x8
	private DynamicArray<HashEntry<CompilerContextData>> m_NativeHashEntries; //Field offset: 0x10
	private Stack<CompilerContextData> m_NativeCompiledGraphPool; //Field offset: 0x18

	private static RenderGraphCompilationCache() { }

	public RenderGraphCompilationCache() { }

	public void Cleanup() { }

	public void Clear() { }

	private bool GetCompilationCache(int hash, int frameIndex, out CompilerContextData outGraph, DynamicArray<HashEntry<CompilerContextData>> hashEntries, Stack<CompilerContextData> pool, SortComparer<HashEntry<CompilerContextData>> comparer) { }

	public bool GetCompilationCache(int hash, int frameIndex, out CompilerContextData outGraph) { }

	private static int HashEntryComparer(HashEntry<TWebSocketReceiveResultGetter> a, HashEntry<TWebSocketReceiveResultGetter> b) { }

}

