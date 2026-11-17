namespace TMPro;

[AddComponentMenu("Mesh/TextMeshPro - Text")]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(MeshRenderer))]
[TMPHelpURL("index")]
public class TextMeshPro : TMP_Text, T
{
	private static ProfilerMarker k_GenerateTextMarker; //Field offset: 0x0
	private static ProfilerMarker k_SetArraySizesMarker; //Field offset: 0x8
	private static ProfilerMarker k_GenerateTextPhaseIMarker; //Field offset: 0x10
	private static ProfilerMarker k_ParseMarkupTextMarker; //Field offset: 0x18
	private static ProfilerMarker k_CharacterLookupMarker; //Field offset: 0x20
	private static ProfilerMarker k_HandleGPOSFeaturesMarker; //Field offset: 0x28
	private static ProfilerMarker k_CalculateVerticesPositionMarker; //Field offset: 0x30
	private static ProfilerMarker k_ComputeTextMetricsMarker; //Field offset: 0x38
	private static ProfilerMarker k_HandleVisibleCharacterMarker; //Field offset: 0x40
	private static ProfilerMarker k_HandleWhiteSpacesMarker; //Field offset: 0x48
	private static ProfilerMarker k_HandleHorizontalLineBreakingMarker; //Field offset: 0x50
	private static ProfilerMarker k_HandleVerticalLineBreakingMarker; //Field offset: 0x58
	private static ProfilerMarker k_SaveGlyphVertexDataMarker; //Field offset: 0x60
	private static ProfilerMarker k_ComputeCharacterAdvanceMarker; //Field offset: 0x68
	private static ProfilerMarker k_HandleCarriageReturnMarker; //Field offset: 0x70
	private static ProfilerMarker k_HandleLineTerminationMarker; //Field offset: 0x78
	private static ProfilerMarker k_SavePageInfoMarker; //Field offset: 0x80
	private static ProfilerMarker k_SaveTextExtentMarker; //Field offset: 0x88
	private static ProfilerMarker k_SaveProcessingStatesMarker; //Field offset: 0x90
	private static ProfilerMarker k_GenerateTextPhaseIIMarker; //Field offset: 0x98
	private static ProfilerMarker k_GenerateTextPhaseIIIMarker; //Field offset: 0xA0
	[SerializeField]
	internal int _SortingLayer; //Field offset: 0x6E8
	[SerializeField]
	internal int _SortingLayerID; //Field offset: 0x6EC
	[SerializeField]
	internal int _SortingOrder; //Field offset: 0x6F0
	[CompilerGenerated]
	private Action<TMP_TextInfo> OnPreRenderText; //Field offset: 0x6F8
	[SerializeField]
	private bool m_hasFontAssetChanged; //Field offset: 0x700
	private float m_previousLossyScaleY; //Field offset: 0x704
	[SerializeField]
	private Renderer m_renderer; //Field offset: 0x708
	private MeshFilter m_meshFilter; //Field offset: 0x710
	private bool m_isFirstAllocation; //Field offset: 0x718
	private int m_max_characters; //Field offset: 0x71C
	private int m_max_numberOfLines; //Field offset: 0x720
	private TMP_SubMesh[] m_subTextObjects; //Field offset: 0x728
	[SerializeField]
	private MaskingTypes m_maskType; //Field offset: 0x730
	private Matrix4x4 m_EnvMapMatrix; //Field offset: 0x734
	private Vector3[] m_RectTransformCorners; //Field offset: 0x778
	private bool m_isRegisteredForEvents; //Field offset: 0x780
	private Dictionary<int, int> materialIndexPairs; //Field offset: 0x788

	public override event Action<TMP_TextInfo> OnPreRenderText
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public override bool autoSizeTextContainer
	{
		 get { } //Length: 8
		 set { } //Length: 156
	}

	public MaskingTypes maskType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override Mesh mesh
	{
		 get { } //Length: 192
	}

	public MeshFilter meshFilter
	{
		 get { } //Length: 292
	}

	public Renderer renderer
	{
		 get { } //Length: 160
	}

	public int sortingLayerID
	{
		 get { } //Length: 148
		 set { } //Length: 180
	}

	public int sortingOrder
	{
		 get { } //Length: 148
		 set { } //Length: 180
	}

	[Obsolete("The TextContainer is now obsolete. Use the RectTransform instead.")]
	public TextContainer textContainer
	{
		 get { } //Length: 8
	}

	public Transform transform
	{
		 get { } //Length: 160
	}

	private static TextMeshPro() { }

	public TextMeshPro() { }

	[CompilerGenerated]
	public override void add_OnPreRenderText(Action<TMP_TextInfo> value) { }

	protected override void Awake() { }

	public void CalculateLayoutInputHorizontal() { }

	public void CalculateLayoutInputVertical() { }

	public override void ClearMesh(bool updateMesh) { }

	public override void ComputeMarginSize() { }

	private void CreateMaterialInstance() { }

	protected override void DestroySubMeshObjects() { }

	private void DisableMasking() { }

	private void EnableMasking() { }

	public override void ForceMeshUpdate(bool ignoreActiveState = null, bool forceTextReparsing = null) { }

	protected virtual void GenerateTextMesh() { }

	public override bool get_autoSizeTextContainer() { }

	public MaskingTypes get_maskType() { }

	public override Mesh get_mesh() { }

	public MeshFilter get_meshFilter() { }

	public Renderer get_renderer() { }

	public int get_sortingLayerID() { }

	public int get_sortingOrder() { }

	public TextContainer get_textContainer() { }

	public Transform get_transform() { }

	protected override Bounds GetCompoundBounds() { }

	protected override Material GetMaterial(Material mat) { }

	protected override Material[] GetMaterials(Material[] mats) { }

	protected override Material[] GetSharedMaterials() { }

	protected override Vector3[] GetTextContainerLocalCorners() { }

	public override TMP_TextInfo GetTextInfo(string text) { }

	internal override void InternalUpdate() { }

	protected override void LoadFontAsset() { }

	protected override void OnDestroy() { }

	protected override void OnDidApplyAnimationProperties() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	private void OnPreRenderObject() { }

	protected override void OnRectTransformDimensionsChange() { }

	protected override void OnTransformParentChanged() { }

	public override void Rebuild(CanvasUpdate update) { }

	[CompilerGenerated]
	public override void remove_OnPreRenderText(Action<TMP_TextInfo> value) { }

	public override void set_autoSizeTextContainer(bool value) { }

	public void set_maskType(MaskingTypes value) { }

	public void set_sortingLayerID(int value) { }

	public void set_sortingOrder(int value) { }

	protected override void SetActiveSubMeshes(bool state) { }

	protected void SetActiveSubTextObjectRenderers(bool state) { }

	public override void SetAllDirty() { }

	internal override int SetArraySizes(TextProcessingElement[] textProcessingArray) { }

	protected override void SetCulling() { }

	protected override void SetFaceColor(Color32 color) { }

	public override void SetLayoutDirty() { }

	public void SetMask(MaskingTypes type, Vector4 maskCoords) { }

	public void SetMask(MaskingTypes type, Vector4 maskCoords, float softnessX, float softnessY) { }

	private void SetMask(MaskingTypes maskType) { }

	private void SetMaskCoordinates(Vector4 coords) { }

	private void SetMaskCoordinates(Vector4 coords, float softX, float softY) { }

	public override void SetMaterialDirty() { }

	private void SetMeshFilters(bool state) { }

	protected override void SetOutlineColor(Color32 color) { }

	protected override void SetOutlineThickness(float thickness) { }

	private void SetPerspectiveCorrection() { }

	protected override void SetShaderDepth() { }

	protected override void SetSharedMaterial(Material mat) { }

	protected override void SetSharedMaterials(Material[] materials) { }

	public override void SetVerticesDirty() { }

	private void UpdateEnvMapMatrix() { }

	public void UpdateFontAsset() { }

	public override void UpdateGeometry(Mesh mesh, int index) { }

	private void UpdateMask() { }

	protected override void UpdateMaterial() { }

	public override void UpdateMeshPadding() { }

	private void UpdateSDFScale(float scaleDelta) { }

	internal void UpdateSubMeshSortingLayerID(int id) { }

	internal void UpdateSubMeshSortingOrder(int order) { }

	public override void UpdateVertexData(TMP_VertexDataUpdateFlags flags) { }

	public override void UpdateVertexData() { }

	private void ValidateEnvMapProperty() { }

}

