namespace UnityEngine.Rendering;

internal class GPUInstanceDataBuffer : IEnumerable<TResult>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__15 : IEnumerable<TSource>, T, IEnumerable<TSource>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GPUComponentSet <>4__this; //Field offset: 0x20
		private int <count>5__2; //Field offset: 0x28
		private int <i>5__3; //Field offset: 0x2C

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetEnumerator>d__15(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[IsReadOnly]
	internal struct ArchetypeIndex
	{
		public readonly int index; //Field offset: 0x0
		public readonly int layoutVersion; //Field offset: 0x4

		public ArchetypeIndex(int index, int layoutVersion) { }

	}

	[IsReadOnly]
	internal struct ComponentIndex
	{
		public readonly int index; //Field offset: 0x0
		public readonly int layoutVersion; //Field offset: 0x4

		public ComponentIndex(int index, int layoutVersion) { }

	}

	internal class InternalGPUInstanceDataBuffer
	{
		public const int kComponentAddressAlignment = null; //Field offset: 0x0
		internal readonly GPUInstanceDataBufferLayout layout; //Field offset: 0x10
		internal readonly NativeList<GPUComponentHandle> components; //Field offset: 0x28
		internal readonly NativeList<int2> componentsArchetypeIndexSpan; //Field offset: 0x30
		internal readonly NativeArray<MetadataValue> componentsMetadata; //Field offset: 0x38
		internal readonly NativeArray<int> componentsGPUAddress; //Field offset: 0x48
		internal readonly NativeArray<int> componentPerInstance; //Field offset: 0x58
		internal readonly NativeArray<int> componentByteSizes; //Field offset: 0x68
		internal readonly NativeArray<int2> componentInstanceIndexRanges; //Field offset: 0x78
		internal readonly NativeArray<int> componentIndices; //Field offset: 0x88
		internal readonly NativeArray<int> instancesCountPrefixSum; //Field offset: 0x98
		internal readonly int gpuBufferByteSize; //Field offset: 0xA8
		internal readonly GraphicsBuffer gpuBuffer; //Field offset: 0xB0
		internal readonly GraphicsBuffer componentsPerInstanceGPUBuffer; //Field offset: 0xB8
		internal readonly GraphicsBuffer componentsGPUAddressGPUBuffer; //Field offset: 0xC0
		internal readonly GraphicsBuffer componentGPUInstanceIndexRangesGPUBuffer; //Field offset: 0xC8
		internal readonly GraphicsBuffer componentByteCountsGPUBuffer; //Field offset: 0xD0

		public InternalGPUInstanceDataBuffer(ref GPUArchetypeManager archetypeManager, in GPUInstanceDataBufferLayout layout) { }

		public void Dispose() { }

		public int FindArchetypeIndex(GPUArchetypeHandle archetype) { }

		public int FindComponentIndex(GPUComponentHandle component) { }

	}

	[IsReadOnly]
	internal struct ReadOnly
	{
		public readonly ReadOnly layout; //Field offset: 0x0
		public readonly ReadOnly<int> componentsGPUAddress; //Field offset: 0x30
		public readonly ReadOnly<int> instancesCountPrefixSum; //Field offset: 0x40
		public readonly ReadOnly<int> componentIndices; //Field offset: 0x50

		public ReadOnly(GPUInstanceDataBuffer buffer) { }

		public int GetComponentGPUAddress(GPUComponentHandle component) { }

		public int GetComponentIndex(GPUComponentHandle component) { }

		public GPUInstanceIndex InstanceGPUHandleToGPUIndex(InstanceGPUHandle gpuHandle) { }

	}

	internal static class UploadKernelID
	{
		public static readonly int kInputComponentsCount; //Field offset: 0x0
		public static readonly int kInputInstancesCount; //Field offset: 0x4
		public static readonly int kInputInstanceData; //Field offset: 0x8
		public static readonly int kInputInstanceIndices; //Field offset: 0xC
		public static readonly int kInputComponentAddresses; //Field offset: 0x10
		public static readonly int kOutputComponentByteCounts; //Field offset: 0x14
		public static readonly int kOutputComponentIndices; //Field offset: 0x18
		public static readonly int kOutputComponentInstanceIndexRanges; //Field offset: 0x1C
		public static readonly int kOutputComponentIsPerInstance; //Field offset: 0x20
		public static readonly int kOutputComponentAddresses; //Field offset: 0x24
		public static readonly int kOutputBuffer; //Field offset: 0x28

		private static UploadKernelID() { }

	}

	public const int MaxGPUInstancDataBufferSize = null; //Field offset: 0x0
	internal const int InvalidIndex = null; //Field offset: 0x0
	private const int ThreadGroupSize = null; //Field offset: 0x0
	private const int UIntPerThread = null; //Field offset: 0x0
	private const int UIntPerThreadGroup = null; //Field offset: 0x0
	private const int MaxThreadGroupsPerDispatch = null; //Field offset: 0x0
	private int m_MainUploadScatterInstancesKernelID; //Field offset: 0x10
	private int m_MainCopyInstancesKernelID; //Field offset: 0x14
	private InternalGPUInstanceDataBuffer m_InternalBuffer; //Field offset: 0x18
	private int m_LayoutVersion; //Field offset: 0x20
	private uint3 m_UploaKernelThreadGroupSize; //Field offset: 0x24
	private ComputeShader m_InstanceDataBufferUploadKernels; //Field offset: 0x30
	private ComputeShader m_InstanceDataBufferCopyKernels; //Field offset: 0x38
	private GraphicsBuffer m_InputInstanceIndicesBuffer; //Field offset: 0x40
	private GraphicsBuffer m_InputComponentAddressesBuffer; //Field offset: 0x48
	private GraphicsBuffer m_OutputComponentIndicesBuffer; //Field offset: 0x50

	public ReadOnly<int> componentByteSizes
	{
		 get { } //Length: 108
	}

	public ReadOnly<int2> componentInstanceIndexRanges
	{
		 get { } //Length: 108
	}

	public ReadOnly<int> componentPerInstance
	{
		 get { } //Length: 108
	}

	public ReadOnly<GPUComponentHandle> components
	{
		 get { } //Length: 100
	}

	public ReadOnly<int> componentsGPUAddress
	{
		 get { } //Length: 108
	}

	public ReadOnly<MetadataValue> componentsMetadata
	{
		 get { } //Length: 108
	}

	public int gpuBufferByteSize
	{
		 get { } //Length: 24
	}

	public int layoutVersion
	{
		 get { } //Length: 8
	}

	public GraphicsBuffer nativeBuffer
	{
		 get { } //Length: 24
	}

	public GPUInstanceDataBuffer(ref GPUArchetypeManager archetypeManager, in GPUInstanceDataBufferLayout layout, GPUResidentDrawerResources resources) { }

	public ReadOnly AsReadOnly() { }

	private static MetadataValue CreateMetadataValue(int nameID, int gpuAddress, bool isPerInstance) { }

	public void Dispose() { }

	private static GraphicsBuffer EnsureBufferCountOrResize(GraphicsBuffer buffer, int requestedCount, int stride) { }

	public ReadOnly<int> get_componentByteSizes() { }

	public ReadOnly<int2> get_componentInstanceIndexRanges() { }

	public ReadOnly<int> get_componentPerInstance() { }

	public ReadOnly<GPUComponentHandle> get_components() { }

	public ReadOnly<int> get_componentsGPUAddress() { }

	public ReadOnly<MetadataValue> get_componentsMetadata() { }

	public int get_gpuBufferByteSize() { }

	public int get_layoutVersion() { }

	public GraphicsBuffer get_nativeBuffer() { }

	public ArchetypeIndex GetArchetypeIndex(GPUArchetypeHandle archetype) { }

	public int GetComponentGPUAddress(ComponentIndex compIndex) { }

	public int GetComponentGPUAddress(GPUComponentHandle component) { }

	public int GetComponentGPUUIntOffset(GPUComponentHandle component) { }

	public ComponentIndex GetComponentIndex(GPUComponentHandle component) { }

	public int GetInstancesCount(in ArchetypeIndex archIndex) { }

	public GPUInstanceIndex InstanceToGPUIndex(in ArchetypeIndex archIndex, int instanceIndex) { }

	public bool IsArchetypeAllocated(GPUArchetypeHandle archetype) { }

	public void QueryInstanceGPUIndices(in RenderWorld renderWorld, NativeArray<InstanceHandle> instances, NativeArray<GPUInstanceIndex> gpuIndices) { }

	public void SetGPULayout(CommandBuffer cmd, ref GPUArchetypeManager archetypeManager, in GPUInstanceDataBufferLayout newLayout, bool submitCmdBuffer) { }

	public void UploadDataToGPU(CommandBuffer cmd, GraphicsBuffer uploadBuffer, in GPUInstanceUploadData uploadData, NativeArray<GPUInstanceIndex> scatterGPUIndices) { }

}

