namespace UnityEngine.TextCore.Text;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal class TextGenerator
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass99_0
	{
		public List<nint> globalFontAssetFallbacks; //Field offset: 0x10

		public <>c__DisplayClass99_0() { }

		internal void <GetGlobalFallbacks>b__0(FontAsset fallback) { }

		internal void <GetGlobalFallbacks>b__1(TextAsset fallback) { }

		internal void <GetGlobalFallbacks>b__2(FontAsset fallback) { }

		internal void <GetGlobalFallbacks>b__3(TextAsset fallback) { }

	}

	public delegate MissingCharacterEventCallback
	{

		public MissingCharacterEventCallback(object object, nint method) { }

		public virtual void Invoke(uint unicode, int stringIndex, TextInfo text, FontAsset fontAsset) { }

	}

	[CompilerGenerated]
	private static bool <IsExecutingJob>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static MissingCharacterEventCallback OnMissingCharacter; //Field offset: 0x8
	internal static readonly bool EnableTextAlignmentAssertions; //Field offset: 0x10
	private TextBackingContainer m_TextBackingArray; //Field offset: 0x10
	internal TextProcessingElement[] m_TextProcessingArray; //Field offset: 0x20
	internal int m_InternalTextProcessingArraySize; //Field offset: 0x28
	[SerializeField]
	protected bool m_VertexBufferAutoSizeReduction; //Field offset: 0x2C
	private char[] m_HtmlTag; //Field offset: 0x30
	internal HighlightState m_HighlightState; //Field offset: 0x38
	protected bool m_IsIgnoringAlignment; //Field offset: 0x4C
	protected bool m_IsTextTruncated; //Field offset: 0x4D
	private Vector3[] m_RectTransformCorners; //Field offset: 0x50
	private float m_MarginWidth; //Field offset: 0x58
	private float m_MarginHeight; //Field offset: 0x5C
	private float m_PreferredWidth; //Field offset: 0x60
	private float m_PreferredHeight; //Field offset: 0x64
	private FontAsset m_CurrentFontAsset; //Field offset: 0x68
	private Material m_CurrentMaterial; //Field offset: 0x70
	private int m_CurrentMaterialIndex; //Field offset: 0x78
	private TextProcessingStack<MaterialReference> m_MaterialReferenceStack; //Field offset: 0x80
	private float m_Padding; //Field offset: 0xD8
	private SpriteAsset m_CurrentSpriteAsset; //Field offset: 0xE0
	private int m_TotalCharacterCount; //Field offset: 0xE8
	private float m_FontSize; //Field offset: 0xEC
	private float m_FontScaleMultiplier; //Field offset: 0xF0
	private bool m_ShouldRenderBitmap; //Field offset: 0xF4
	private float m_CurrentFontSize; //Field offset: 0xF8
	private TextProcessingStack<float> m_SizeStack; //Field offset: 0x100
	protected TextProcessingStack<int>[] m_TextStyleStacks; //Field offset: 0x120
	protected int m_TextStyleStackDepth; //Field offset: 0x128
	private FontStyles m_FontStyleInternal; //Field offset: 0x12C
	private FontStyleStack m_FontStyleStack; //Field offset: 0x130
	private TextFontWeight m_FontWeightInternal; //Field offset: 0x13C
	private TextProcessingStack<TextFontWeight> m_FontWeightStack; //Field offset: 0x140
	private TextAlignment m_LineJustification; //Field offset: 0x160
	private TextProcessingStack<TextAlignment> m_LineJustificationStack; //Field offset: 0x168
	private float _m_BaselineOffset; //Field offset: 0x188
	private TextProcessingStack<float> m_BaselineOffsetStack; //Field offset: 0x190
	private Color32 m_FontColor32; //Field offset: 0x1B0
	private Color32 m_HtmlColor; //Field offset: 0x1B4
	private Color32 m_UnderlineColor; //Field offset: 0x1B8
	private Color32 m_StrikethroughColor; //Field offset: 0x1BC
	private TextProcessingStack<Color32> m_ColorStack; //Field offset: 0x1C0
	private TextProcessingStack<Color32> m_UnderlineColorStack; //Field offset: 0x1E0
	private TextProcessingStack<Color32> m_StrikethroughColorStack; //Field offset: 0x200
	private TextProcessingStack<Color32> m_HighlightColorStack; //Field offset: 0x220
	private TextProcessingStack<HighlightState> m_HighlightStateStack; //Field offset: 0x240
	private TextProcessingStack<int> m_ItalicAngleStack; //Field offset: 0x270
	private TextColorGradient m_ColorGradientPreset; //Field offset: 0x290
	private TextProcessingStack<TextColorGradient> m_ColorGradientStack; //Field offset: 0x298
	private bool m_ColorGradientPresetIsTinted; //Field offset: 0x2C0
	private TextProcessingStack<int> m_ActionStack; //Field offset: 0x2C8
	private float _m_LineOffset; //Field offset: 0x2E8
	private float _m_LineHeight; //Field offset: 0x2EC
	private bool m_IsDrivenLineSpacing; //Field offset: 0x2F0
	private float m_CSpacing; //Field offset: 0x2F4
	private float m_MonoSpacing; //Field offset: 0x2F8
	private bool m_DuoSpace; //Field offset: 0x2FC
	private float _m_XAdvance; //Field offset: 0x300
	private float m_TagLineIndent; //Field offset: 0x304
	private float m_TagIndent; //Field offset: 0x308
	private TextProcessingStack<float> m_IndentStack; //Field offset: 0x310
	private bool m_TagNoParsing; //Field offset: 0x330
	private int m_CharacterCount; //Field offset: 0x334
	private int m_FirstCharacterOfLine; //Field offset: 0x338
	private int m_LastCharacterOfLine; //Field offset: 0x33C
	private int m_FirstVisibleCharacterOfLine; //Field offset: 0x340
	private int m_LastVisibleCharacterOfLine; //Field offset: 0x344
	private float m_MaxLineAscender; //Field offset: 0x348
	private float m_MaxLineDescender; //Field offset: 0x34C
	private int m_LineNumber; //Field offset: 0x350
	private int m_LineVisibleCharacterCount; //Field offset: 0x354
	private int m_LineVisibleSpaceCount; //Field offset: 0x358
	private int m_FirstOverflowCharacterIndex; //Field offset: 0x35C
	private float m_MarginLeft; //Field offset: 0x360
	private float m_MarginRight; //Field offset: 0x364
	private float m_Width; //Field offset: 0x368
	private Extents m_MeshExtents; //Field offset: 0x36C
	private float m_MaxCapHeight; //Field offset: 0x37C
	private float m_MaxAscender; //Field offset: 0x380
	private float m_MaxDescender; //Field offset: 0x384
	private bool m_IsNonBreakingSpace; //Field offset: 0x388
	private WordWrapState m_SavedWordWrapState; //Field offset: 0x390
	private WordWrapState m_SavedLineState; //Field offset: 0x728
	private WordWrapState m_SavedEllipsisState; //Field offset: 0xAC0
	private WordWrapState m_SavedLastValidState; //Field offset: 0xE58
	private WordWrapState m_SavedSoftLineBreakState; //Field offset: 0x11F0
	private TextElementType m_TextElementType; //Field offset: 0x1588
	private bool m_isTextLayoutPhase; //Field offset: 0x1589
	private int m_SpriteIndex; //Field offset: 0x158C
	private Color32 m_SpriteColor; //Field offset: 0x1590
	private TextElement m_CachedTextElement; //Field offset: 0x1598
	private Color32 m_HighlightColor; //Field offset: 0x15A0
	private float m_CharWidthAdjDelta; //Field offset: 0x15A4
	private float m_MaxFontSize; //Field offset: 0x15A8
	private float m_MinFontSize; //Field offset: 0x15AC
	private int m_AutoSizeIterationCount; //Field offset: 0x15B0
	private int m_AutoSizeMaxIterationCount; //Field offset: 0x15B4
	private float m_StartOfLineAscender; //Field offset: 0x15B8
	private float m_LineSpacingDelta; //Field offset: 0x15BC
	internal MaterialReference[] m_MaterialReferences; //Field offset: 0x15C0
	private int m_SpriteCount; //Field offset: 0x15C8
	private TextProcessingStack<int> m_StyleStack; //Field offset: 0x15D0
	private TextProcessingStack<WordWrapState> m_EllipsisInsertionCandidateStack; //Field offset: 0x15F0
	private int m_SpriteAnimationId; //Field offset: 0x19A8
	private int m_ItalicAngle; //Field offset: 0x19AC
	private Vector3 m_FXScale; //Field offset: 0x19B0
	private Quaternion m_FXRotation; //Field offset: 0x19BC
	private int m_LastBaseGlyphIndex; //Field offset: 0x19CC
	private float m_PageAscender; //Field offset: 0x19D0
	private RichTextTagAttribute[] m_XmlAttribute; //Field offset: 0x19D8
	private float[] m_AttributeParameterValues; //Field offset: 0x19E0
	private Dictionary<int, int> m_MaterialReferenceIndexLookup; //Field offset: 0x19E8
	private bool m_IsCalculatingPreferredValues; //Field offset: 0x19F0
	private bool m_TintSprite; //Field offset: 0x19F1
	protected SpecialCharacter m_Ellipsis; //Field offset: 0x19F8
	protected SpecialCharacter m_Underline; //Field offset: 0x1A18
	private TextElementInfo[] m_InternalTextElementInfo; //Field offset: 0x1A38

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool IsExecutingJob
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		 set { } //Length: 80
	}

	public bool isTextTruncated
	{
		 get { } //Length: 8
	}

	private float m_BaselineOffset
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	private float m_LineHeight
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	private float m_LineOffset
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	private float m_XAdvance
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	private bool NeedToRound
	{
		 get { } //Length: 8
	}

	public TextGenerator() { }

	protected virtual Vector2 CalculatePreferredValues(ref float fontSize, Vector2 marginSize, bool isTextAutoSizingEnabled, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	private void ClearMarkupTagAttributes() { }

	private static void ClearMesh(bool updateMesh, TextInfo textInfo) { }

	internal void CloseAllLinkTags(TextInfo textInfo) { }

	internal void CloseLastLinkTag(TextInfo textInfo) { }

	private void CloseLinkTag(TextInfo textInfo, int index) { }

	private void ComputeMarginSize(Rect rect, Vector4 margins) { }

	protected void DoMissingGlyphCallback(uint unicode, int stringIndex, FontAsset fontAsset, TextInfo textInfo) { }

	private void DrawTextHighlight(Vector3 start, Vector3 end, Color32 highlightColor, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	private void DrawUnderlineMesh(Vector3 start, Vector3 end, float startScale, float endScale, float maxScale, float sdfScale, Color32 underlineColor, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	private void EnsureMeshInfoCapacityForMaterialReferences(TextInfo textInfo, TextGenerationSettings generationSettings) { }

	public void GenerateText(TextGenerationSettings settings, TextInfo textInfo) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void GenerateTextMesh(TextGenerationSettings generationSettings, TextInfo textInfo) { }

	[CompilerGenerated]
	internal static bool get_IsExecutingJob() { }

	public bool get_isTextTruncated() { }

	private float get_m_BaselineOffset() { }

	private float get_m_LineHeight() { }

	private float get_m_LineOffset() { }

	private float get_m_XAdvance() { }

	private bool get_NeedToRound() { }

	protected bool GetEllipsisSpecialCharacter(TextGenerationSettings generationSettings) { }

	public Vector2 GetPreferredValues(TextGenerationSettings settings, TextInfo textInfo) { }

	private Vector2 GetPreferredValuesInternal(TextGenerationSettings generationSettings, TextInfo textInfo) { }

	protected bool GetSpecialCharacters(TextGenerationSettings generationSettings) { }

	private static SpriteCharacter GetSpriteCharacterFromSpriteAssetThreadSafe(uint unicode, SpriteAsset spriteAsset) { }

	private static SpriteCharacter GetSpriteFromFallbacksThreadSafe(uint unicode, List<SpriteAsset> fallbacks, HashSet<int> searched) { }

	private TextElement GetTextElement(TextGenerationSettings generationSettings, uint unicode, FontAsset fontAsset, FontStyles fontStyle, TextFontWeight fontWeight, out bool isUsingAlternativeTypeface, bool populateLigatures) { }

	protected bool GetUnderlineSpecialCharacter(TextGenerationSettings generationSettings) { }

	private void InsertNewLine(int i, float baseScale, float currentElementScale, float currentEmScale, float boldSpacingAdjustment, float characterSpacingAdjustment, float width, float lineGap, ref bool isMaxVisibleDescenderSet, ref float maxVisibleDescender, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	public void LayoutPhase(TextInfo textInfo, TextGenerationSettings generationSettings, float maxVisibleDescender) { }

	public void ParsingPhase(TextInfo textInfo, TextGenerationSettings generationSettings, out uint charCode, out float maxVisibleDescender) { }

	private bool PopulateFontAsset(TextGenerationSettings generationSettings, TextProcessingElement[] textProcessingArray) { }

	private void PopulateTextBackingArray(in RenderedText sourceText) { }

	private void PopulateTextProcessingArray(TextGenerationSettings generationSettings) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void Prepare(TextGenerationSettings generationSettings, TextInfo textInfo) { }

	internal bool PrepareFontAsset(TextGenerationSettings generationSettings) { }

	private int RestoreWordWrappingState(ref WordWrapState state, TextInfo textInfo) { }

	private float Round(float v) { }

	private void SaveGlyphVertexInfo(float padding, float stylePadding, Color32 vertexColor, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	private void SaveSpriteVertexInfo(Color32 vertexColor, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	private void SaveWordWrappingState(ref WordWrapState state, int index, int count, TextInfo textInfo) { }

	[CompilerGenerated]
	internal static void set_IsExecutingJob(bool value) { }

	private void set_m_BaselineOffset(float value) { }

	private void set_m_LineHeight(float value) { }

	private void set_m_LineOffset(float value) { }

	private void set_m_XAdvance(float value) { }

	private int SetArraySizes(TextProcessingElement[] textProcessingArray, TextGenerationSettings generationSettings, TextInfo textInfo) { }

	private bool ValidateHtmlTag(TextProcessingElement[] chars, int startIndex, out int endIndex, TextGenerationSettings generationSettings, TextInfo textInfo, out bool isThreadSuccess) { }

}

