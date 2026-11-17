namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal class CompilerContextData : T9
{
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	public struct PassIterator
	{
		private readonly CompilerContextData m_Ctx; //Field offset: 0x0
		private int m_Index; //Field offset: 0x8

		[IsReadOnly]
		public PassData Current
		{
			 get { } //Length: 88
		}

		public PassIterator(CompilerContextData ctx) { }

		public PassData get_Current() { }

		public PassIterator GetEnumerator() { }

		public bool MoveNext() { }

	}

	public enum Version : int
	{
		Initial = null,
		Count = null,
		Latest = null,
	}

	public ResourcesData resources; //Field offset: 0x10
	public NativeList<PassData> passData; //Field offset: 0x18
	public NativeList<PassData> compactedNonCulledRasterPasses; //Field offset: 0x20
	public Dictionary<int, GraphicsFence> fences; //Field offset: 0x28
	public DynamicArray<Name> passNames; //Field offset: 0x30
	public NativeList<PassInputData> inputData; //Field offset: 0x38
	public NativeList<PassOutputData> outputData; //Field offset: 0x40
	public NativeList<PassFragmentData> fragmentData; //Field offset: 0x48
	public NativeList<ResourceHandle> sampledData; //Field offset: 0x50
	public NativeList<ResourceHandle> createData; //Field offset: 0x58
	public NativeList<ResourceHandle> destroyData; //Field offset: 0x60
	public NativeList<PassRandomWriteData> randomAccessResourceData; //Field offset: 0x68
	public NativeList<NativePassData> nativePassData; //Field offset: 0x70
	public NativeList<SubPassDescriptor> nativeSubPassData; //Field offset: 0x78
	private bool m_AreNativeListsAllocated; //Field offset: 0x80

	public NativePassIterator NativePasses
	{
		 get { } //Length: 8
	}

	public PassIterator Passes
	{
		 get { } //Length: 8
	}

	public CompilerContextData() { }

	private void AllocateNativeDataStructuresIfNeeded(int estimatedNumPasses) { }

	private void Cleanup() { }

	public void Clear() { }

	public void CullAllPasses(bool isCulled) { }

	public void Dispose() { }

	public NativePassIterator get_NativePasses() { }

	public PassIterator get_Passes() { }

	public Name GetFullPassName(int passId) { }

	internal List<NativePassData> GetNativePasses() { }

	internal List<PassData> GetPasses() { }

	public string GetPassName(int passId) { }

	public string GetResourceName(in ResourceHandle h) { }

	public string GetResourceVersionedName(in ResourceHandle h) { }

	public TextureUVOrigin GetTextureUVOrigin(in TextureHandle targetHandle) { }

	public void Initialize(RenderGraphResourceRegistry resourceRegistry, int estimatedNumPasses) { }

	public ReadOnlySpan<ResourceReaderData> Readers(in ResourceHandle h) { }

	public ResourceReaderData ResourceReader(in ResourceHandle h, int i) { }

	public void TagAllPasses(int value) { }

	public bool TryAddToFragmentList(in TextureAccess access, int listFirstIndex, int numItems, out string errorMessage) { }

	public bool TryAddToRandomAccessResourceList(in ResourceHandle h, int randomWriteSlotIndex, bool preserveCounterValue, int listFirstIndex, int numItems, out string errorMessage) { }

	public ResourceUnversionedData UnversionedResourceData(in ResourceHandle h) { }

	public ResourceVersionedData VersionedResourceData(in ResourceHandle h) { }

}

