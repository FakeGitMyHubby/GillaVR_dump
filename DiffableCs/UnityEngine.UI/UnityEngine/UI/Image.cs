namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Image", 11)]
[RequireComponent(typeof(CanvasRenderer))]
[UGUIHelpURL("Image")]
public class Image : MaskableGraphic, IEnumerable<TResult2>, T, IEnumerable<T>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Graphic> <>9__27_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Raycast>b__27_0(Graphic g1, Graphic g2) { }

	}

	public enum FillMethod : int
	{
		Horizontal = null,
		Vertical = null,
		Radial90 = null,
		Radial180 = null,
		Radial360 = null,
	}

	public enum Origin180 : int
	{
		Bottom = null,
		Left = null,
		Top = null,
		Right = null,
	}

	public enum Origin90 : int
	{
		BottomLeft = null,
		TopLeft = null,
		TopRight = null,
		BottomRight = null,
	}

	public enum OriginHorizontal : int
	{
		Left = null,
		Right = null,
	}

	public enum OriginVertical : int
	{
		Bottom = null,
		Top = null,
	}

	public enum Type : int
	{
		Simple = null,
		Sliced = null,
		Tiled = null,
		Filled = null,
	}

	protected static Material s_ETC1DefaultUI; //Field offset: 0x0
	private static SecondarySpriteTexture[] s_TempNewSecondaryTextures; //Field offset: 0x8
	private static readonly Vector2[] s_VertScratch; //Field offset: 0x10
	private static readonly Vector2[] s_UVScratch; //Field offset: 0x18
	private static readonly Vector3[] s_Xy; //Field offset: 0x20
	private static readonly Vector3[] s_Uv; //Field offset: 0x28
	private static List<Image> m_TrackedTexturelessImages; //Field offset: 0x30
	private static bool s_Initialized; //Field offset: 0x38
	[FormerlySerializedAs("m_Frame")]
	[SerializeField]
	private Sprite m_Sprite; //Field offset: 0xD8
	private Sprite m_OverrideSprite; //Field offset: 0xE0
	[SerializeField]
	private Type m_Type; //Field offset: 0xE8
	[SerializeField]
	private bool m_PreserveAspect; //Field offset: 0xEC
	[SerializeField]
	private bool m_FillCenter; //Field offset: 0xED
	[SerializeField]
	private FillMethod m_FillMethod; //Field offset: 0xF0
	[Range(0, 1)]
	[SerializeField]
	private float m_FillAmount; //Field offset: 0xF4
	[SerializeField]
	private bool m_FillClockwise; //Field offset: 0xF8
	[SerializeField]
	private int m_FillOrigin; //Field offset: 0xFC
	private float m_AlphaHitTestMinimumThreshold; //Field offset: 0x100
	private bool m_Tracked; //Field offset: 0x104
	[SerializeField]
	private bool m_UseSpriteMesh; //Field offset: 0x105
	[SerializeField]
	private float m_PixelsPerUnitMultiplier; //Field offset: 0x108
	private float m_CachedReferencePixelsPerUnit; //Field offset: 0x10C
	private SecondarySpriteTexture[] m_SecondaryTextures; //Field offset: 0x110

	private Sprite activeSprite
	{
		 get { } //Length: 120
	}

	public float alphaHitTestMinimumThreshold
	{
		 get { } //Length: 8
		 set { } //Length: 320
	}

	public static Material defaultETC1GraphicMaterial
	{
		 get { } //Length: 236
	}

	[Obsolete("eventAlphaThreshold has been deprecated. Use eventMinimumAlphaThreshold instead (UnityUpgradable) -> alphaHitTestMinimumThreshold")]
	public float eventAlphaThreshold
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public float fillAmount
	{
		 get { } //Length: 8
		 set { } //Length: 156
	}

	public bool fillCenter
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public bool fillClockwise
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public FillMethod fillMethod
	{
		 get { } //Length: 8
		 set { } //Length: 120
	}

	public int fillOrigin
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public virtual float flexibleHeight
	{
		 get { } //Length: 8
	}

	public virtual float flexibleWidth
	{
		 get { } //Length: 8
	}

	public bool hasBorder
	{
		 get { } //Length: 184
	}

	public virtual int layoutPriority
	{
		 get { } //Length: 8
	}

	public override Texture mainTexture
	{
		 get { } //Length: 376
	}

	public override Material material
	{
		 get { } //Length: 300
		 set { } //Length: 4
	}

	public virtual float minHeight
	{
		 get { } //Length: 8
	}

	public virtual float minWidth
	{
		 get { } //Length: 8
	}

	protected float multipliedPixelsPerUnit
	{
		 get { } //Length: 28
	}

	public Sprite overrideSprite
	{
		 get { } //Length: 4
		 set { } //Length: 136
	}

	public float pixelsPerUnit
	{
		 get { } //Length: 244
	}

	public float pixelsPerUnitMultiplier
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public virtual float preferredHeight
	{
		 get { } //Length: 236
	}

	public virtual float preferredWidth
	{
		 get { } //Length: 236
	}

	public bool preserveAspect
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	internal SecondarySpriteTexture[] secondaryTextures
	{
		 get { } //Length: 8
	}

	public Sprite sprite
	{
		 get { } //Length: 8
		 set { } //Length: 880
	}

	public Type type
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public bool useSpriteMesh
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	private static Image() { }

	protected Image() { }

	[CompilerGenerated]
	internal static bool <CheckSecondaryTexturesChanged>g__Compare|93_0(SecondarySpriteTexture[] array1, SecondarySpriteTexture[] array2) { }

	[CompilerGenerated]
	private void <set_sprite>g__ResetAlphaHitThresholdIfNeeded|11_0() { }

	[CompilerGenerated]
	private bool <set_sprite>g__SpriteSupportsAlphaHitTest|11_1() { }

	private static void AddQuad(VertexHelper vertexHelper, Vector3[] quadPositions, Color32 color, Vector3[] quadUVs) { }

	private static void AddQuad(VertexHelper vertexHelper, Vector2 posMin, Vector2 posMax, Color32 color, Vector2 uvMin, Vector2 uvMax) { }

	public virtual void CalculateLayoutInputHorizontal() { }

	public virtual void CalculateLayoutInputVertical() { }

	private bool CheckSecondaryTexturesChanged(Sprite sprite, ref SecondarySpriteTexture[] newSecondaryTextures) { }

	private bool CheckSecondaryTexturesChanged(Sprite sprite) { }

	private static void ClearArray(ref SecondarySpriteTexture[] array) { }

	public void DisableSpriteOptimizations() { }

	private void GenerateFilledSprite(VertexHelper toFill, bool preserveAspect) { }

	private void GenerateSimpleSprite(VertexHelper vh, bool lPreserveAspect) { }

	private void GenerateSlicedSprite(VertexHelper toFill) { }

	private void GenerateSprite(VertexHelper vh, bool lPreserveAspect) { }

	private void GenerateTiledSprite(VertexHelper toFill) { }

	private Sprite get_activeSprite() { }

	public float get_alphaHitTestMinimumThreshold() { }

	public static Material get_defaultETC1GraphicMaterial() { }

	public float get_eventAlphaThreshold() { }

	public float get_fillAmount() { }

	public bool get_fillCenter() { }

	public bool get_fillClockwise() { }

	public FillMethod get_fillMethod() { }

	public int get_fillOrigin() { }

	public virtual float get_flexibleHeight() { }

	public virtual float get_flexibleWidth() { }

	public bool get_hasBorder() { }

	public virtual int get_layoutPriority() { }

	public override Texture get_mainTexture() { }

	public override Material get_material() { }

	public virtual float get_minHeight() { }

	public virtual float get_minWidth() { }

	protected float get_multipliedPixelsPerUnit() { }

	public Sprite get_overrideSprite() { }

	public float get_pixelsPerUnit() { }

	public float get_pixelsPerUnitMultiplier() { }

	public virtual float get_preferredHeight() { }

	public virtual float get_preferredWidth() { }

	public bool get_preserveAspect() { }

	internal SecondarySpriteTexture[] get_secondaryTextures() { }

	public Sprite get_sprite() { }

	public Type get_type() { }

	public bool get_useSpriteMesh() { }

	private Vector4 GetAdjustedBorders(Vector4 border, Rect adjustedRect) { }

	private Vector4 GetDrawingDimensions(bool shouldPreserveAspect) { }

	public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera) { }

	private Vector2 MapCoordinate(Vector2 local, Rect rect) { }

	public virtual void OnAfterDeserialize() { }

	public virtual void OnBeforeSerialize() { }

	protected override void OnCanvasHierarchyChanged() { }

	protected override void OnDidApplyAnimationProperties() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	protected override void OnPopulateMesh(VertexHelper toFill) { }

	private void PreserveSpriteAspectRatio(ref Rect rect, Vector2 spriteSize) { }

	private static bool RadialCut(Vector3[] xy, Vector3[] uv, float fill, bool invert, int corner) { }

	private static void RadialCut(Vector3[] xy, float cos, float sin, bool invert, int corner) { }

	private static void RebuildImage(SpriteAtlas spriteAtlas) { }

	public void set_alphaHitTestMinimumThreshold(float value) { }

	public void set_eventAlphaThreshold(float value) { }

	public void set_fillAmount(float value) { }

	public void set_fillCenter(bool value) { }

	public void set_fillClockwise(bool value) { }

	public void set_fillMethod(FillMethod value) { }

	public void set_fillOrigin(int value) { }

	public override void set_material(Material value) { }

	public void set_overrideSprite(Sprite value) { }

	public void set_pixelsPerUnitMultiplier(float value) { }

	public void set_preserveAspect(bool value) { }

	public void set_sprite(Sprite value) { }

	public void set_type(Type value) { }

	public void set_useSpriteMesh(bool value) { }

	public override void SetNativeSize() { }

	internal void SetSecondaryTextures(CanvasRenderer renderer) { }

	private static void TrackImage(Image g) { }

	private void TrackSprite() { }

	private static void UnTrackImage(Image g) { }

	protected override void UpdateMaterial() { }

}

