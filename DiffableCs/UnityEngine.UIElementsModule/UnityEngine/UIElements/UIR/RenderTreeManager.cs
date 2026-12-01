namespace UnityEngine.UIElements.UIR;

internal class RenderTreeManager : IEnumerator<ValueTuple<int, GoreSection, Along, Vector3, Vector3, Vector3>>
{
	internal struct ElementInsertionData
	{
		public VisualElement element; //Field offset: 0x0
		public bool canceled; //Field offset: 0x8

	}

	private struct EntryProcessingInfo
	{
		public RenderData renderData; //Field offset: 0x0
		public VisualsProcessingType type; //Field offset: 0x8
		public Entry rootEntry; //Field offset: 0x10

	}

	internal class VisualChangesProcessor : T
	{
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal MeshWriteData <.cctor>b__2_0() { }

		}

		private enum VisualsProcessingType : int
		{
			Head = null,
			Tail = null,
		}

		private static readonly ProfilerMarker k_GenerateEntriesMarker; //Field offset: 0x0
		private static readonly ProfilerMarker k_ConvertEntriesToCommandsMarker; //Field offset: 0x8
		private static readonly ProfilerMarker k_UpdateOpacityIdMarker; //Field offset: 0x10
		private RenderTreeManager m_RenderTreeManager; //Field offset: 0x10
		private MeshGenerationContext m_MeshGenerationContext; //Field offset: 0x18
		private BaseElementBuilder m_ElementBuilder; //Field offset: 0x20
		private List<EntryProcessingInfo> m_EntryProcessingList; //Field offset: 0x28
		private List<EntryProcessor> m_Processors; //Field offset: 0x30
		private bool <disposed>k__BackingField; //Field offset: 0x38

		protected bool disposed
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public BaseElementBuilder elementBuilder
		{
			 get { } //Length: 8
		}

		public MeshGenerationContext meshGenerationContext
		{
			 get { } //Length: 8
		}

		private static VisualChangesProcessor() { }

		public VisualChangesProcessor(RenderTreeManager renderTreeManager) { }

		public void ConvertEntriesToCommands(ref ChainBuilderStats stats) { }

		private void DepthFirstOnVisualsChanged(RenderData renderData, uint dirtyID, bool hierarchical, ref ChainBuilderStats stats) { }

		public void Dispose() { }

		protected void Dispose(bool disposing) { }

		private static void DoUpdateOpacityId(RenderData renderData, RenderTreeManager renderTreeManager, MeshHandle mesh) { }

		protected bool get_disposed() { }

		public BaseElementBuilder get_elementBuilder() { }

		public MeshGenerationContext get_meshGenerationContext() { }

		public void ProcessOnVisualsChanged(RenderData renderData, uint dirtyID, ref ChainBuilderStats stats) { }

		public void ScheduleMeshGenerationJobs() { }

		private void set_disposed(bool value) { }

		public static void UpdateOpacityId(RenderData renderData, RenderTreeManager renderTreeManager) { }

		private static void UpdateWorldFlipsWinding(RenderData renderData) { }

	}

	private static EntryPool s_SharedEntryPool; //Field offset: 0x0
	private static readonly ProfilerMarker k_MarkerProcess; //Field offset: 0x8
	private static readonly ProfilerMarker k_MarkerSerialize; //Field offset: 0x10
	private RenderTreeCompositor m_Compositor; //Field offset: 0x10
	private VisualChangesProcessor m_VisualChangesProcessor; //Field offset: 0x18
	private LinkedPool<RenderChainCommand> m_CommandPool; //Field offset: 0x20
	private LinkedPool<ExtraRenderData> m_ExtraDataPool; //Field offset: 0x28
	private BasicNodePool<MeshHandle> m_MeshHandleNodePool; //Field offset: 0x30
	private BasicNodePool<GraphicEntry> m_GraphicEntryPool; //Field offset: 0x38
	private Dictionary<RenderData, ExtraRenderData> m_ExtraData; //Field offset: 0x40
	internal List<ElementInsertionData> m_InsertionList; //Field offset: 0x48
	private MeshGenerationDeferrer m_MeshGenerationDeferrer; //Field offset: 0x50
	private Material m_DefaultMat; //Field offset: 0x58
	private bool m_BlockDirtyRegistration; //Field offset: 0x60
	private ChainBuilderStats m_Stats; //Field offset: 0x64
	private uint m_StatsElementsAdded; //Field offset: 0xC0
	private uint m_StatsElementsRemoved; //Field offset: 0xC4
	private TextureRegistry m_TextureRegistry; //Field offset: 0xC8
	private OpacityIdAccelerator <opacityIdAccelerator>k__BackingField; //Field offset: 0xD0
	private ObjectPool<RenderData> m_RenderDataPool; //Field offset: 0xD8
	private ObjectPool<RenderTree> m_RenderTreePool; //Field offset: 0xE0
	private TextureSlotCount <textureSlotCount>k__BackingField; //Field offset: 0xE8
	private bool <disposed>k__BackingField; //Field offset: 0xEC
	private RenderTree m_RootRenderTree; //Field offset: 0xF0
	private BaseVisualElementPanel <panel>k__BackingField; //Field offset: 0xF8
	private UIRenderDevice <device>k__BackingField; //Field offset: 0x100
	private AtlasBase <atlas>k__BackingField; //Field offset: 0x108
	private VectorImageManager <vectorImageManager>k__BackingField; //Field offset: 0x110
	private TempMeshAllocatorImpl <tempMeshAllocator>k__BackingField; //Field offset: 0x118
	private readonly MeshWriteDataPool <meshWriteDataPool>k__BackingField; //Field offset: 0x120
	public EntryRecorder entryRecorder; //Field offset: 0x128
	private MeshGenerationNodeManager <meshGenerationNodeManager>k__BackingField; //Field offset: 0x130
	private JobManager <jobManager>k__BackingField; //Field offset: 0x138
	internal UIRVEShaderInfoAllocator shaderInfoAllocator; //Field offset: 0x140
	private readonly bool <drawInCameras>k__BackingField; //Field offset: 0x148
	private readonly bool <isFlat>k__BackingField; //Field offset: 0x149
	private readonly bool <forceGammaRendering>k__BackingField; //Field offset: 0x14A

	internal AtlasBase atlas
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	internal UIRenderDevice device
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	protected bool disposed
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal bool drawInCameras
	{
		 get { } //Length: 8
	}

	public BaseElementBuilder elementBuilder
	{
		 get { } //Length: 24
	}

	internal EntryPool entryPool
	{
		 get { } //Length: 88
	}

	public bool forceGammaRendering
	{
		 get { } //Length: 8
	}

	internal bool isFlat
	{
		 get { } //Length: 8
	}

	internal JobManager jobManager
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public MeshGenerationDeferrer meshGenerationDeferrer
	{
		 get { } //Length: 8
	}

	public MeshGenerationNodeManager meshGenerationNodeManager
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	internal MeshWriteDataPool meshWriteDataPool
	{
		 get { } //Length: 8
	}

	public OpacityIdAccelerator opacityIdAccelerator
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal BaseVisualElementPanel panel
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal RenderTree rootRenderTree
	{
		 set { } //Length: 124
	}

	internal ChainBuilderStats statsByRef
	{
		 get { } //Length: 8
	}

	internal TempMeshAllocatorImpl tempMeshAllocator
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	internal TextureRegistry textureRegistry
	{
		 get { } //Length: 8
	}

	public TextureSlotCount textureSlotCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal VectorImageManager vectorImageManager
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	internal VisualChangesProcessor visualChangesProcessor
	{
		 get { } //Length: 8
	}

	private static RenderTreeManager() { }

	public RenderTreeManager(BaseVisualElementPanel panel) { }

	internal RenderChainCommand AllocCommand() { }

	public void CancelInsertion(VisualElement ve) { }

	private void DepthFirstProcessChanges(RenderTree renderTree) { }

	private void DepthFirstRepaintTextured(RenderData renderData) { }

	private void DepthFirstRepaintTextured(RenderTree renderTree) { }

	protected void Dispose(bool disposing) { }

	public void Dispose() { }

	internal void FreeCommand(RenderChainCommand cmd) { }

	public void FreeExtraData(RenderData renderData) { }

	public void FreeExtraMeshes(RenderData renderData) { }

	internal AtlasBase get_atlas() { }

	internal UIRenderDevice get_device() { }

	protected bool get_disposed() { }

	internal bool get_drawInCameras() { }

	public BaseElementBuilder get_elementBuilder() { }

	internal EntryPool get_entryPool() { }

	public bool get_forceGammaRendering() { }

	internal bool get_isFlat() { }

	internal JobManager get_jobManager() { }

	public MeshGenerationDeferrer get_meshGenerationDeferrer() { }

	public MeshGenerationNodeManager get_meshGenerationNodeManager() { }

	internal MeshWriteDataPool get_meshWriteDataPool() { }

	public OpacityIdAccelerator get_opacityIdAccelerator() { }

	internal BaseVisualElementPanel get_panel() { }

	internal ChainBuilderStats get_statsByRef() { }

	internal TempMeshAllocatorImpl get_tempMeshAllocator() { }

	internal TextureRegistry get_textureRegistry() { }

	public TextureSlotCount get_textureSlotCount() { }

	internal VectorImageManager get_vectorImageManager() { }

	internal VisualChangesProcessor get_visualChangesProcessor() { }

	public ExtraRenderData GetOrAddExtraData(RenderData renderData) { }

	internal RenderData GetPooledRenderData() { }

	internal RenderTree GetPooledRenderTree(RenderTreeManager renderTreeManager, RenderData rootRenderData) { }

	public void InsertExtraMesh(RenderData renderData, MeshHandle mesh) { }

	public void InsertTexture(RenderData renderData, Texture src, TextureId id, bool isAtlas) { }

	public void InsertVectorImage(RenderData renderData, VectorImage vi) { }

	public void ProcessChanges() { }

	private void ProcessChildAdded(VisualElement ve) { }

	private void RegisterDirty(VisualElement ve, RenderDataDirtyTypes dirtyTypes, RenderDataDirtyTypeClasses dirtyClasses) { }

	private void RenderNestedTrees() { }

	public void RenderRootTree() { }

	public void RenderSingleTree(RenderTree renderTree, RenderTexture nestedTreeRT, RectInt nestedTreeViewport, Rect bounds) { }

	internal void RepaintTexturedElements() { }

	public void ResetGraphicEntries(RenderData renderData) { }

	internal void ReturnPoolRenderData(RenderData data) { }

	internal void ReturnPoolRenderTree(RenderTree tree) { }

	private static void ReverseDepthFirstDisposeRenderTrees(RenderTree renderTree) { }

	private void SerializeRootTreeCommands() { }

	private void set_atlas(AtlasBase value) { }

	private void set_device(UIRenderDevice value) { }

	private void set_disposed(bool value) { }

	private void set_jobManager(JobManager value) { }

	private void set_meshGenerationNodeManager(MeshGenerationNodeManager value) { }

	private void set_opacityIdAccelerator(OpacityIdAccelerator value) { }

	private void set_panel(BaseVisualElementPanel value) { }

	internal void set_rootRenderTree(RenderTree value) { }

	private void set_tempMeshAllocator(TempMeshAllocatorImpl value) { }

	public void set_textureSlotCount(TextureSlotCount value) { }

	private void set_vectorImageManager(VectorImageManager value) { }

	public void UIEOnChildAdded(VisualElement ve) { }

	public void UIEOnChildRemoving(VisualElement ve) { }

	public void UIEOnChildrenReordered(VisualElement ve) { }

	public void UIEOnClippingChanged(VisualElement ve, bool hierarchical) { }

	public void UIEOnColorChanged(VisualElement ve) { }

	public void UIEOnDisableRenderingChanged(VisualElement ve) { }

	public void UIEOnOpacityChanged(VisualElement ve, bool hierarchical = null) { }

	public void UIEOnRenderHintsChanged(VisualElement ve) { }

	public void UIEOnTransformOrSizeChanged(VisualElement ve, bool transformChanged, bool clipRectSizeChanged) { }

	public void UIEOnVisualsChanged(VisualElement ve, bool hierarchical) { }

}

