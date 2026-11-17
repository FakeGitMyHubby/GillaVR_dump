namespace TMPro;

[AddComponentMenu("UI (Canvas)/TextMeshPro - Text (UI)", 11)]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasRenderer))]
[TMPHelpURL("index")]
public class TextMeshProUGUI : TMP_Text, Func<Rotate, Rotate, bool>
{
	[CompilerGenerated]
	private sealed class <DelayedGraphicRebuild>d__18 : Func<InputEventPtr, InputDevice, bool>, T, Func<Ratio, Ratio, bool>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TextMeshProUGUI <>4__this; //Field offset: 0x20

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
		public <DelayedGraphicRebuild>d__18(int <>1__state) { }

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

	private struct LineSegment
	{
		public Vector3 Point1; //Field offset: 0x0
		public Vector3 Point2; //Field offset: 0xC

		public LineSegment(Vector3 p1, Vector3 p2) { }

	}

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
	private bool m_isRebuildingLayout; //Field offset: 0x6E8
	private Coroutine m_DelayedGraphicRebuild; //Field offset: 0x6F0
	private Coroutine m_DelayedMaterialRebuild; //Field offset: 0x6F8
	private bool m_ShouldUpdateCulling; //Field offset: 0x700
	private Rect m_ClipRect; //Field offset: 0x704
	private bool m_ValidRect; //Field offset: 0x714
	[CompilerGenerated]
	private Action<TMP_TextInfo> OnPreRenderText; //Field offset: 0x718
	[SerializeField]
	private bool m_hasFontAssetChanged; //Field offset: 0x720
	protected TMP_SubMeshUI[] m_subTextObjects; //Field offset: 0x728
	private float m_previousLossyScaleY; //Field offset: 0x730
	private Vector3[] m_RectTransformCorners; //Field offset: 0x738
	private CanvasRenderer m_canvasRenderer; //Field offset: 0x740
	private Canvas m_canvas; //Field offset: 0x748
	private float m_CanvasScaleFactor; //Field offset: 0x750
	private bool m_isFirstAllocation; //Field offset: 0x754
	private int m_max_characters; //Field offset: 0x758
	[SerializeField]
	private Material m_baseMaterial; //Field offset: 0x760
	private bool m_isScrollRegionSet; //Field offset: 0x768
	[SerializeField]
	private Vector4 m_maskOffset; //Field offset: 0x76C
	private Matrix4x4 m_EnvMapMatrix; //Field offset: 0x77C
	private bool m_isRegisteredForEvents; //Field offset: 0x7BC
	private Dictionary<int, int> materialIndexPairs; //Field offset: 0x7C0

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
		 set { } //Length: 160
	}

	public CanvasRenderer canvasRenderer
	{
		 get { } //Length: 160
	}

	public Vector4 maskOffset
	{
		 get { } //Length: 20
		 set { } //Length: 44
	}

	public override Material materialForRendering
	{
		 get { } //Length: 96
	}

	public override Mesh mesh
	{
		 get { } //Length: 8
	}

	private static TextMeshProUGUI() { }

	public TextMeshProUGUI() { }

	[CompilerGenerated]
	public override void add_OnPreRenderText(Action<TMP_TextInfo> value) { }

	protected override void Awake() { }

	public void CalculateLayoutInputHorizontal() { }

	public void CalculateLayoutInputVertical() { }

	public override void ClearMesh() { }

	public override void ComputeMarginSize() { }

	public override void Cull(Rect clipRect, bool validRect) { }

	[IteratorStateMachine(typeof(<DelayedGraphicRebuild>d__18))]
	private IEnumerator DelayedGraphicRebuild() { }

	[IteratorStateMachine(typeof(<DelayedMaterialRebuild>d__19))]
	private IEnumerator DelayedMaterialRebuild() { }

	protected override void DestroySubMeshObjects() { }

	private void DisableMasking() { }

	private void EnableMasking() { }

	public override void ForceMeshUpdate(bool ignoreActiveState = null, bool forceTextReparsing = null) { }

	protected virtual void GenerateTextMesh() { }

	public override bool get_autoSizeTextContainer() { }

	public CanvasRenderer get_canvasRenderer() { }

	public Vector4 get_maskOffset() { }

	public override Material get_materialForRendering() { }

	public override Mesh get_mesh() { }

	private Canvas GetCanvas() { }

	internal override Rect GetCanvasSpaceClippingRect() { }

	protected override Bounds GetCompoundBounds() { }

	protected override Material GetMaterial(Material mat) { }

	protected override Material[] GetMaterials(Material[] mats) { }

	public override Material GetModifiedMaterial(Material baseMaterial) { }

	protected override Material[] GetSharedMaterials() { }

	protected override Vector3[] GetTextContainerLocalCorners() { }

	public override TMP_TextInfo GetTextInfo(string text) { }

	protected override void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale) { }

	protected override void InternalCrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha) { }

	internal override void InternalUpdate() { }

	protected override void LoadFontAsset() { }

	protected override void OnCanvasHierarchyChanged() { }

	protected override void OnDestroy() { }

	protected override void OnDidApplyAnimationProperties() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	private void OnPreRenderCanvas() { }

	protected override void OnRectTransformDimensionsChange() { }

	protected override void OnTransformParentChanged() { }

	public override void Rebuild(CanvasUpdate update) { }

	public override void RecalculateClipping() { }

	[CompilerGenerated]
	public override void remove_OnPreRenderText(Action<TMP_TextInfo> value) { }

	public override void set_autoSizeTextContainer(bool value) { }

	public void set_maskOffset(Vector4 value) { }

	protected override void SetActiveSubMeshes(bool state) { }

	public override void SetAllDirty() { }

	internal override int SetArraySizes(TextProcessingElement[] textProcessingArray) { }

	protected override void SetCulling() { }

	protected override void SetFaceColor(Color32 color) { }

	public override void SetLayoutDirty() { }

	public override void SetMaterialDirty() { }

	private void SetMeshArrays(int size) { }

	protected override void SetOutlineColor(Color32 color) { }

	protected override void SetOutlineThickness(float thickness) { }

	private void SetPerspectiveCorrection() { }

	protected override void SetShaderDepth() { }

	protected override void SetSharedMaterial(Material mat) { }

	protected override void SetSharedMaterials(Material[] materials) { }

	public override void SetVerticesDirty() { }

	internal override void UpdateCulling() { }

	private void UpdateEnvMapMatrix() { }

	public void UpdateFontAsset() { }

	public override void UpdateGeometry(Mesh mesh, int index) { }

	private void UpdateMask() { }

	protected override void UpdateMaterial() { }

	public override void UpdateMeshPadding() { }

	private void UpdateSDFScale(float scaleDelta) { }

	private void UpdateSubObjectPivot() { }

	public override void UpdateVertexData() { }

	public override void UpdateVertexData(TMP_VertexDataUpdateFlags flags) { }

	private void ValidateEnvMapProperty() { }

}

