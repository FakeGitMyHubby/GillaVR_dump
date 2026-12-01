namespace UnityEngine.Rendering.RenderGraphModule;

internal abstract class RenderGraphPass
{
	private class SharedObjectPool`1 : SharedObjectPoolBase
	{
		protected class DebugDataContainer
		{
			private readonly Dictionary<string, Dictionary<EntityId, DebugData>> m_Container; //Field offset: 0x10

			public DebugDataContainer() { }

			public bool AddExecution(string graphName, EntityId executionId, string executionName) { }

			public bool AddGraph(string graphName) { }

			public void Clear() { }

			public void DeleteExecutionIds(string renderGraph, List<EntityId> executionIds) { }

			public DebugData GetDebugData(string renderGraph, EntityId executionId) { }

			public List<DebugExecutionItem> GetExecutions(string graphName) { }

			public List<string> GetRenderGraphs() { }

			public void Invalidate() { }

			public bool RemoveGraph(string graphName) { }

			public void SetDebugData(string renderGraph, EntityId executionId, DebugData data) { }

		}

		private static readonly ObjectPool<T> s_Pool; //Field offset: 0x0

		private static SharedObjectPool`1() { }

		public SharedObjectPool`1() { }

		private static ObjectPool<T> AllocatePool() { }

		public override void Clear() { }

		public static T Get() { }

		public static void Release(T toRelease) { }

	}

	private string <name>k__BackingField; //Field offset: 0x10
	private int <index>k__BackingField; //Field offset: 0x18
	private RenderGraphPassType <type>k__BackingField; //Field offset: 0x1C
	private ProfilingSampler <customSampler>k__BackingField; //Field offset: 0x20
	private bool <enableAsyncCompute>k__BackingField; //Field offset: 0x28
	private bool <allowPassCulling>k__BackingField; //Field offset: 0x29
	private bool <allowGlobalState>k__BackingField; //Field offset: 0x2A
	private bool <enableFoveatedRasterization>k__BackingField; //Field offset: 0x2B
	private ExtendedFeatureFlags <extendedFeatureFlags>k__BackingField; //Field offset: 0x2C
	private TextureAccess <depthAccess>k__BackingField; //Field offset: 0x30
	private TextureAccess[] <colorBufferAccess>k__BackingField; //Field offset: 0x50
	private int <colorBufferMaxIndex>k__BackingField; //Field offset: 0x58
	private bool <hasShadingRateImage>k__BackingField; //Field offset: 0x5C
	private TextureAccess <shadingRateAccess>k__BackingField; //Field offset: 0x60
	private bool <hasShadingRateStates>k__BackingField; //Field offset: 0x7C
	private ShadingRateFragmentSize <shadingRateFragmentSize>k__BackingField; //Field offset: 0x80
	private ShadingRateCombiner <primitiveShadingRateCombiner>k__BackingField; //Field offset: 0x84
	private ShadingRateCombiner <fragmentShadingRateCombiner>k__BackingField; //Field offset: 0x88
	private TextureAccess[] <fragmentInputAccess>k__BackingField; //Field offset: 0x90
	private int <fragmentInputMaxIndex>k__BackingField; //Field offset: 0x98
	private RandomWriteResourceInfo[] <randomAccessResource>k__BackingField; //Field offset: 0xA0
	private int <randomAccessResourceMaxIndex>k__BackingField; //Field offset: 0xA8
	private bool <generateDebugData>k__BackingField; //Field offset: 0xAC
	private bool <allowRendererListCulling>k__BackingField; //Field offset: 0xAD
	public List<ResourceHandle>[] resourceReadLists; //Field offset: 0xB0
	public List<ResourceHandle>[] resourceWriteLists; //Field offset: 0xB8
	public List<ResourceHandle>[] transientResourceList; //Field offset: 0xC0
	public List<RendererListHandle> usedRendererListList; //Field offset: 0xC8
	public List<ValueTuple<TextureHandle, int>> setGlobalsList; //Field offset: 0xD0
	public bool useAllGlobalTextures; //Field offset: 0xD8
	public List<ResourceHandle> implicitReadsList; //Field offset: 0xE0

	public bool allowGlobalState
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public bool allowPassCulling
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public bool allowRendererListCulling
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public TextureAccess[] colorBufferAccess
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public int colorBufferMaxIndex
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public ProfilingSampler customSampler
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public TextureAccess depthAccess
	{
		 get { } //Length: 20
		protected set { } //Length: 28
	}

	public bool enableAsyncCompute
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public bool enableFoveatedRasterization
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public ExtendedFeatureFlags extendedFeatureFlags
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public TextureAccess[] fragmentInputAccess
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public int fragmentInputMaxIndex
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public ShadingRateCombiner fragmentShadingRateCombiner
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public bool generateDebugData
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public bool hasShadingRateImage
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public bool hasShadingRateStates
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public int index
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public string name
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public ShadingRateCombiner primitiveShadingRateCombiner
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public RandomWriteResourceInfo[] randomAccessResource
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public int randomAccessResourceMaxIndex
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public TextureAccess shadingRateAccess
	{
		 get { } //Length: 20
		protected set { } //Length: 28
	}

	public ShadingRateFragmentSize shadingRateFragmentSize
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public RenderGraphPassType type
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public RenderGraphPass() { }

	public void AddResourceRead(in ResourceHandle res) { }

	public void AddResourceWrite(in ResourceHandle res) { }

	public void AddTransientResource(in ResourceHandle res) { }

	public void AllowGlobalState(bool value) { }

	public void AllowPassCulling(bool value) { }

	public void AllowRendererListCulling(bool value) { }

	public void Clear() { }

	public void ComputeHash(ref HashFNV1A32 generator, RenderGraphResourceRegistry resources) { }

	private static void ComputeHashForTextureAccess(ref HashFNV1A32 generator, in ResourceHandle handle, in TextureAccess textureAccess) { }

	private void ComputeTextureHash(ref HashFNV1A32 generator, in ResourceHandle handle, RenderGraphResourceRegistry resources) { }

	public void EnableAsyncCompute(bool value) { }

	public void EnableFoveatedRasterization(bool value) { }

	public abstract void Execute(InternalRenderGraphContext renderGraphContext) { }

	public void GenerateDebugData(bool value) { }

	public bool get_allowGlobalState() { }

	public bool get_allowPassCulling() { }

	public bool get_allowRendererListCulling() { }

	public TextureAccess[] get_colorBufferAccess() { }

	public int get_colorBufferMaxIndex() { }

	public ProfilingSampler get_customSampler() { }

	public TextureAccess get_depthAccess() { }

	public bool get_enableAsyncCompute() { }

	public bool get_enableFoveatedRasterization() { }

	public ExtendedFeatureFlags get_extendedFeatureFlags() { }

	public TextureAccess[] get_fragmentInputAccess() { }

	public int get_fragmentInputMaxIndex() { }

	public ShadingRateCombiner get_fragmentShadingRateCombiner() { }

	public bool get_generateDebugData() { }

	public bool get_hasShadingRateImage() { }

	public bool get_hasShadingRateStates() { }

	public int get_index() { }

	public string get_name() { }

	public ShadingRateCombiner get_primitiveShadingRateCombiner() { }

	public RandomWriteResourceInfo[] get_randomAccessResource() { }

	public int get_randomAccessResourceMaxIndex() { }

	public TextureAccess get_shadingRateAccess() { }

	public ShadingRateFragmentSize get_shadingRateFragmentSize() { }

	public RenderGraphPassType get_type() { }

	public abstract int GetRenderFuncHash() { }

	public bool HasRenderAttachments() { }

	public abstract bool HasRenderFunc() { }

	public bool IsAttachment(in TextureHandle res) { }

	public bool IsRead(in ResourceHandle res) { }

	public bool IsTransient(in ResourceHandle res) { }

	public bool IsWritten(in ResourceHandle res) { }

	public abstract void Release(RenderGraphObjectPool pool) { }

	protected void set_allowGlobalState(bool value) { }

	protected void set_allowPassCulling(bool value) { }

	protected void set_allowRendererListCulling(bool value) { }

	protected void set_colorBufferAccess(TextureAccess[] value) { }

	protected void set_colorBufferMaxIndex(int value) { }

	protected void set_customSampler(ProfilingSampler value) { }

	protected void set_depthAccess(TextureAccess value) { }

	protected void set_enableAsyncCompute(bool value) { }

	protected void set_enableFoveatedRasterization(bool value) { }

	protected void set_extendedFeatureFlags(ExtendedFeatureFlags value) { }

	protected void set_fragmentInputAccess(TextureAccess[] value) { }

	protected void set_fragmentInputMaxIndex(int value) { }

	protected void set_fragmentShadingRateCombiner(ShadingRateCombiner value) { }

	protected void set_generateDebugData(bool value) { }

	protected void set_hasShadingRateImage(bool value) { }

	protected void set_hasShadingRateStates(bool value) { }

	protected void set_index(int value) { }

	protected void set_name(string value) { }

	protected void set_primitiveShadingRateCombiner(ShadingRateCombiner value) { }

	protected void set_randomAccessResource(RandomWriteResourceInfo[] value) { }

	protected void set_randomAccessResourceMaxIndex(int value) { }

	protected void set_shadingRateAccess(TextureAccess value) { }

	protected void set_shadingRateFragmentSize(ShadingRateFragmentSize value) { }

	internal void set_type(RenderGraphPassType value) { }

	public void SetColorBuffer(in TextureHandle resource, int index) { }

	public void SetColorBufferRaw(in TextureHandle resource, int index, AccessFlags accessFlags, int mipLevel, int depthSlice) { }

	public void SetDepthBuffer(in TextureHandle resource, DepthAccess flags) { }

	public void SetDepthBufferRaw(in TextureHandle resource, AccessFlags accessFlags, int mipLevel, int depthSlice) { }

	public void SetExtendedFeatureFlags(ExtendedFeatureFlags value) { }

	public void SetFragmentInputRaw(in TextureHandle resource, int index, AccessFlags accessFlags, int mipLevel, int depthSlice) { }

	public void SetRandomWriteResourceRaw(in ResourceHandle resource, int index, bool preserveCounterValue, AccessFlags accessFlags) { }

	public void SetShadingRateCombiner(ShadingRateCombinerStage stage, ShadingRateCombiner combiner) { }

	public void SetShadingRateFragmentSize(ShadingRateFragmentSize shadingRateFragmentSize) { }

	public void SetShadingRateImage(in TextureHandle shadingRateImage, AccessFlags accessFlags, int mipLevel, int depthSlice) { }

	public void SetShadingRateImageRaw(in TextureHandle shadingRateImage) { }

	public void UseRendererList(in RendererListHandle rendererList) { }

}

