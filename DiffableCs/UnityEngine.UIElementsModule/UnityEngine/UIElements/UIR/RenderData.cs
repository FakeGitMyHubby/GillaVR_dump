namespace UnityEngine.UIElements.UIR;

internal class RenderData
{
	public VisualElement owner; //Field offset: 0x10
	public RenderTree renderTree; //Field offset: 0x18
	public RenderData parent; //Field offset: 0x20
	public RenderData prevSibling; //Field offset: 0x28
	public RenderData nextSibling; //Field offset: 0x30
	public RenderData firstChild; //Field offset: 0x38
	public RenderData lastChild; //Field offset: 0x40
	public RenderData groupTransformAncestor; //Field offset: 0x48
	public RenderData boneTransformAncestor; //Field offset: 0x50
	public RenderData prevDirty; //Field offset: 0x58
	public RenderData nextDirty; //Field offset: 0x60
	public RenderDataFlags flags; //Field offset: 0x68
	public int depthInRenderTree; //Field offset: 0x6C
	public RenderDataDirtyTypes dirtiedValues; //Field offset: 0x70
	public uint dirtyID; //Field offset: 0x74
	public RenderChainCommand firstHeadCommand; //Field offset: 0x78
	public RenderChainCommand lastHeadCommand; //Field offset: 0x80
	public RenderChainCommand firstTailCommand; //Field offset: 0x88
	public RenderChainCommand lastTailCommand; //Field offset: 0x90
	public bool localFlipsWinding; //Field offset: 0x98
	public bool worldFlipsWinding; //Field offset: 0x99
	public bool worldTransformScaleZero; //Field offset: 0x9A
	public ClipMethod clipMethod; //Field offset: 0x9C
	public int childrenStencilRef; //Field offset: 0xA0
	public int childrenMaskDepth; //Field offset: 0xA4
	public MeshHandle headMesh; //Field offset: 0xA8
	public MeshHandle tailMesh; //Field offset: 0xB0
	public Matrix4x4 verticesSpace; //Field offset: 0xB8
	public BMPAlloc transformID; //Field offset: 0xF8
	public BMPAlloc clipRectID; //Field offset: 0x100
	public BMPAlloc opacityID; //Field offset: 0x108
	public BMPAlloc textCoreSettingsID; //Field offset: 0x110
	public BMPAlloc colorID; //Field offset: 0x118
	public BMPAlloc backgroundColorID; //Field offset: 0x120
	public BMPAlloc borderLeftColorID; //Field offset: 0x128
	public BMPAlloc borderTopColorID; //Field offset: 0x130
	public BMPAlloc borderRightColorID; //Field offset: 0x138
	public BMPAlloc borderBottomColorID; //Field offset: 0x140
	public BMPAlloc tintColorID; //Field offset: 0x148
	public float compositeOpacity; //Field offset: 0x150
	public float backgroundAlpha; //Field offset: 0x154
	public BasicNode<GraphicEntry> graphicEntries; //Field offset: 0x158
	public bool pendingRepaint; //Field offset: 0x160
	public bool pendingHierarchicalRepaint; //Field offset: 0x161
	private Rect m_ClippingRect; //Field offset: 0x164
	private Rect m_ClippingRectMinusGroup; //Field offset: 0x174
	private bool m_ClippingRectIsInfinite; //Field offset: 0x184

	public Rect clippingRect
	{
		 get { } //Length: 60
		 set { } //Length: 20
	}

	internal bool clippingRectIsInfinite
	{
		 get { } //Length: 48
		 set { } //Length: 8
	}

	public Rect clippingRectMinusGroup
	{
		 get { } //Length: 60
		 set { } //Length: 20
	}

	public bool hasExtraData
	{
		 get { } //Length: 12
	}

	public bool hasExtraMeshes
	{
		 get { } //Length: 12
	}

	public bool isClippingRectDirty
	{
		 get { } //Length: 12
	}

	public bool isGroupTransform
	{
		 get { } //Length: 12
	}

	public bool isIgnoringDynamicColorHint
	{
		 get { } //Length: 12
	}

	public bool isNestedRenderTreeRoot
	{
		 get { } //Length: 12
	}

	public bool isSubTreeQuad
	{
		 get { } //Length: 12
	}

	public RenderData() { }

	public static bool AllocatesID(BMPAlloc alloc) { }

	public Rect get_clippingRect() { }

	internal bool get_clippingRectIsInfinite() { }

	public Rect get_clippingRectMinusGroup() { }

	public bool get_hasExtraData() { }

	public bool get_hasExtraMeshes() { }

	public bool get_isClippingRectDirty() { }

	public bool get_isGroupTransform() { }

	public bool get_isIgnoringDynamicColorHint() { }

	public bool get_isNestedRenderTreeRoot() { }

	public bool get_isSubTreeQuad() { }

	private static void GetLocalClippingRect(VisualElement owner, out Rect localRect) { }

	public static bool InheritsID(BMPAlloc alloc) { }

	public void Init() { }

	private static Rect IntersectClipRects(Rect rect, Rect parentRect) { }

	public void Reset() { }

	public void set_clippingRect(Rect value) { }

	internal void set_clippingRectIsInfinite(bool value) { }

	public void set_clippingRectMinusGroup(Rect value) { }

	internal void UpdateClippingRect() { }

}

