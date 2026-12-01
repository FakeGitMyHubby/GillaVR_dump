namespace UnityEngine.UIElements;

internal class UITKTextHandle : TextHandle
{
	internal static readonly float k_MinPadding; //Field offset: 0x0
	internal ATGTextEventHandler m_ATGTextEventHandler; //Field offset: 0xD8
	private bool uvsAreGenerated; //Field offset: 0xE0
	private float <LastPixelPerPoint>k__BackingField; //Field offset: 0xE4
	private Nullable<float> <MeasuredWidth>k__BackingField; //Field offset: 0xE8
	private float <RoundedWidth>k__BackingField; //Field offset: 0xF0
	private Nullable<float> <ATGMeasuredWidth>k__BackingField; //Field offset: 0xF4
	private float <ATGRoundedWidth>k__BackingField; //Field offset: 0xFC
	internal TextEventHandler m_TextEventHandler; //Field offset: 0x100
	protected TextElement m_TextElement; //Field offset: 0x108

	internal Nullable<float> ATGMeasuredWidth
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal float ATGRoundedWidth
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override bool IsPlaceholder
	{
		 get { } //Length: 52
	}

	internal float LastPixelPerPoint
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Nullable<float> MeasuredWidth
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal float RoundedWidth
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static UITKTextHandle() { }

	public UITKTextHandle(TextElement te) { }

	public override void AddToPermanentCacheAndGenerateMesh() { }

	private void ComputeNativeTextSize(in string textToMeasure, float width, MeasureMode widthMode, float height, MeasureMode heightMode, Nullable<float> fontsize = null) { }

	public void ComputeSettingsAndUpdate() { }

	public Vector2 ComputeTextSize(in RenderedText textToMeasure, float width, float height, Nullable<float> fontsize = null) { }

	public Vector2 ComputeTextSize(string textToMeasure, float width, MeasureMode widthMode, float height, MeasureMode heightMode, Nullable<float> fontsize = null) { }

	internal bool ConvertUssToNativeTextGenerationSettings(string textToMeasure = null, Nullable<float> fontsize = null) { }

	internal virtual bool ConvertUssToTextGenerationSettings(bool populateScreenRect, Nullable<float> fontsize = null) { }

	internal void EnsureIsReadyForJobs() { }

	internal Nullable<float> get_ATGMeasuredWidth() { }

	internal float get_ATGRoundedWidth() { }

	public override bool get_IsPlaceholder() { }

	internal float get_LastPixelPerPoint() { }

	internal Nullable<float> get_MeasuredWidth() { }

	internal float get_RoundedWidth() { }

	internal override TextAsset GetICUAsset() { }

	protected override float GetPixelsPerPoint() { }

	private TextOverflowMode GetTextOverflowMode() { }

	internal float GetVertexPadding(FontAsset fontAsset) { }

	public void HandleATag() { }

	public void HandleLinkAndATagCallbacks() { }

	public void HandleLinkTag() { }

	private ValueTuple<bool, bool> hasLinkAndHyperlink() { }

	public bool HasMissingGlyphs(NativeTextInfo textInfo, ref Dictionary<EntityId, HashSet<uint>> missingGlyphsPerFontAsset) { }

	internal override bool IsAdvancedTextEnabledForElement() { }

	public bool IsElided() { }

	public void ProcessMeshInfos(NativeTextInfo textInfo, ref List<List<List<int>>> textElementIndicesByMesh, ref List<bool> hasMultipleColorsByMesh) { }

	internal void ReleaseResourcesIfPossible() { }

	public override void RemoveFromPermanentCacheATG() { }

	internal void set_ATGMeasuredWidth(Nullable<float> value) { }

	internal void set_ATGRoundedWidth(float value) { }

	internal void set_LastPixelPerPoint(float value) { }

	internal void set_MeasuredWidth(Nullable<float> value) { }

	internal void set_RoundedWidth(float value) { }

	public override void SetDirty() { }

	public void ShapeText() { }

	internal bool TextLibraryCanElide() { }

	internal void UpdateATGTextEventHandler() { }

	public void UpdateMesh() { }

	public ValueTuple<NativeTextInfo, bool> UpdateNative() { }

}

