namespace UnityEngine.UIElements.UIR;

internal class RenderTreeCompositor : TValue
{
	public struct AtlasBlock
	{
		public int width; //Field offset: 0x0
		public int height; //Field offset: 0x4
		public RectInt rect; //Field offset: 0x8
		public Rect uvRect; //Field offset: 0x18
		public RenderTexture texture; //Field offset: 0x28

		public AtlasBlock(int w, int h, RectInt r, Rect uv) { }

	}

	private class DrawOperation
	{
		private DrawOperationType m_Type; //Field offset: 0x10
		private VisualElement m_VisualElement; //Field offset: 0x18
		private RenderTree m_RenderTree; //Field offset: 0x20
		private PostProcessingPass m_FilterPass; //Field offset: 0x28
		private int m_FilterPassIndex; //Field offset: 0x78
		private FilterFunction m_Filter; //Field offset: 0x80
		public RectInt bounds; //Field offset: 0xF0
		public RectInt drawSourceBounds; //Field offset: 0x100
		public Vector4 drawSourceTexOffsets; //Field offset: 0x110
		public AtlasBlock dstAtlasBlock; //Field offset: 0x120
		public TextureId dstTextureId; //Field offset: 0x150
		public DrawOperation parent; //Field offset: 0x158
		public DrawOperation firstChild; //Field offset: 0x160
		public DrawOperation lastChild; //Field offset: 0x168
		public DrawOperation prevSibling; //Field offset: 0x170
		public DrawOperation nextSibling; //Field offset: 0x178

		public FilterFunction filter
		{
			 get { } //Length: 16
		}

		public PostProcessingPass FilterPass
		{
			 get { } //Length: 16
		}

		public int FilterPassIndex
		{
			 get { } //Length: 8
		}

		public RenderTree renderTree
		{
			 get { } //Length: 8
		}

		public DrawOperationType type
		{
			 get { } //Length: 8
		}

		public VisualElement visualElement
		{
			 get { } //Length: 8
		}

		public DrawOperation() { }

		public void AddChild(DrawOperation op) { }

		public FilterFunction get_filter() { }

		public PostProcessingPass get_FilterPass() { }

		public int get_FilterPassIndex() { }

		public RenderTree get_renderTree() { }

		public DrawOperationType get_type() { }

		public VisualElement get_visualElement() { }

		public void Init(VisualElement ve, in PostProcessingPass filterPass, int filterPassIndex, FilterFunction filter) { }

		public void Init(RenderTree renderTree) { }

		private void InitPointers() { }

		public void Reset() { }

	}

	private enum DrawOperationType : int
	{
		Undefined = null,
		RenderTree = null,
		Effect = null,
	}

	private static Vector4[] s_UVRects; //Field offset: 0x0
	private readonly RenderTreeManager m_RenderTreeManager; //Field offset: 0x10
	private DrawOperation m_RootOperation; //Field offset: 0x18
	private List<RenderTexture> m_AllocatedTextures; //Field offset: 0x20
	private MaterialPropertyBlock m_Block; //Field offset: 0x28
	private ObjectPool<DrawOperation> m_DrawOperationPool; //Field offset: 0x30
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x38

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static RenderTreeCompositor() { }

	public RenderTreeCompositor(RenderTreeManager owner) { }

	private void AddChildrenOperations_DepthFirst(DrawOperation parentOperation, RenderTree renderTree) { }

	private void ApplyEffectParameters(PostProcessingPass effect, FilterFunction filter, VisualElement source, bool readsGamma) { }

	private void AssignTextureIds_DepthFirst(DrawOperation op) { }

	private void BuildDrawOperationTree(RenderTree rootRenderTree) { }

	private void CleanupOperation_PostOrder(DrawOperation op) { }

	private void CleanupOperationTree() { }

	protected void Dispose(bool disposing) { }

	public void Dispose() { }

	private void ExecuteDrawOperation_PostOrder(DrawOperation op) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	private static PostProcessingMargins GetReadMargins(PostProcessingPass effect, FilterFunction func) { }

	private static PostProcessingMargins GetWriteMargins(PostProcessingPass effect, FilterFunction func) { }

	public void RenderNestedPasses() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	public void Update(RenderTree rootRenderTree) { }

	private void UpdateDrawBounds_PostOrder(DrawOperation op) { }

}

