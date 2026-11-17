namespace UnityEngine.UIElements.UIR;

internal class RenderTree
{
	private struct OpacityIdUpdateJob : TValue
	{
		[NativeDisableContainerSafetyRestriction]
		public NativeSlice<Vertex> oldVerts; //Field offset: 0x0
		[NativeDisableContainerSafetyRestriction]
		public NativeSlice<Vertex> newVerts; //Field offset: 0x10
		public Color32 opacityData; //Field offset: 0x20

		public void Execute(int i) { }

	}

	private static readonly ProfilerMarker k_MarkerClipProcessing; //Field offset: 0x0
	private static readonly ProfilerMarker k_MarkerOpacityProcessing; //Field offset: 0x8
	private static readonly ProfilerMarker k_MarkerColorsProcessing; //Field offset: 0x10
	private static readonly ProfilerMarker k_MarkerTransformProcessing; //Field offset: 0x18
	private static readonly ProfilerMarker k_MarkerVisualsProcessing; //Field offset: 0x20
	private RenderTreeManager m_RenderTreeManager; //Field offset: 0x10
	private DepthOrderedDirtyTracking m_DirtyTracker; //Field offset: 0x18
	private RenderChainCommand m_FirstCommand; //Field offset: 0x48
	private RenderData m_RootRenderData; //Field offset: 0x50
	public TextureId quadTextureId; //Field offset: 0x58
	public RectInt quadRect; //Field offset: 0x5C
	public Rect quadUVRect; //Field offset: 0x6C
	public GCHandlePool m_GCHandlePool; //Field offset: 0x80
	internal RenderTree parent; //Field offset: 0x88
	internal RenderTree firstChild; //Field offset: 0x90
	internal RenderTree nextSibling; //Field offset: 0x98
	private AllowedClasses m_AllowedDirtyClasses; //Field offset: 0xA0

	internal DepthOrderedDirtyTracking dirtyTracker
	{
		 get { } //Length: 8
	}

	internal RenderChainCommand firstCommand
	{
		 get { } //Length: 8
	}

	internal bool isRootRenderTree
	{
		 get { } //Length: 60
	}

	internal RenderTreeManager renderTreeManager
	{
		 get { } //Length: 8
	}

	internal RenderData rootRenderData
	{
		 get { } //Length: 8
	}

	private static RenderTree() { }

	public RenderTree() { }

	internal void ChildWillBeRemoved(RenderData renderData) { }

	private void DepthFirstResetTextures(RenderData renderData) { }

	public void Dispose() { }

	internal DepthOrderedDirtyTracking get_dirtyTracker() { }

	internal RenderChainCommand get_firstCommand() { }

	internal bool get_isRootRenderTree() { }

	internal RenderTreeManager get_renderTreeManager() { }

	internal RenderData get_rootRenderData() { }

	public void Init(RenderTreeManager renderTreeManager, RenderData rootRenderData) { }

	internal void OnRenderCommandAdded(RenderChainCommand command) { }

	internal void OnRenderCommandsRemoved(RenderChainCommand firstCommand, RenderChainCommand lastCommand) { }

	public void OnRenderDataOpacityIdChanged(RenderData renderData) { }

	public void OnRenderDataTransformOrSizeChanged(RenderData renderData, bool transformChanged, bool clipRectSizeChanged) { }

	public void OnRenderDataVisualsChanged(RenderData renderData, bool hierarchical) { }

	public void ProcessChanges(ref ChainBuilderStats stats) { }

	public void Reset() { }

}

