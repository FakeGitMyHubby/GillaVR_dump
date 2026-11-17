namespace TMPro;

public abstract class TMP_Text : MaskableGraphic
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TMP_SpriteGlyph, uint> <>9__32_0; //Field offset: 0x8
		public static Func<TMP_SpriteCharacter, uint> <>9__33_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal uint <SortCharacterTable>b__33_0(TMP_SpriteCharacter c) { }

		internal uint <SortGlyphTable>b__32_0(TMP_SpriteGlyph item) { }

	}

	protected struct CharacterSubstitution
	{
		public int index; //Field offset: 0x0
		public uint unicode; //Field offset: 0x4

		public CharacterSubstitution(int index, uint unicode) { }

	}

	public delegate MissingCharacterEventCallback
	{

		public MissingCharacterEventCallback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(int unicode, int stringIndex, string text, TMP_FontAsset fontAsset, TMP_Text textComponent, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(int unicode, int stringIndex, string text, TMP_FontAsset fontAsset, TMP_Text textComponent) { }

	}

	protected struct SpecialCharacter
	{
		public TMP_Character character; //Field offset: 0x0
		public TMP_FontAsset fontAsset; //Field offset: 0x8
		public Material material; //Field offset: 0x10
		public int materialIndex; //Field offset: 0x18

		public SpecialCharacter(TMP_Character character, int materialIndex) { }

	}

	[DefaultMember("Item")]
	private struct TextBackingContainer
	{
		private uint[] m_Array; //Field offset: 0x0
		private int m_Index; //Field offset: 0x8

		public int Capacity
		{
			 get { } //Length: 24
		}

		public int Count
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public uint Item
		{
			 get { } //Length: 48
			 set { } //Length: 96
		}

		public uint[] Text
		{
			 get { } //Length: 8
		}

		public TextBackingContainer(int size) { }

		public int get_Capacity() { }

		public int get_Count() { }

		public uint get_Item(int index) { }

		public uint[] get_Text() { }

		public void Resize(int size) { }

		public void set_Count(int value) { }

		public void set_Item(int index, uint value) { }

	}

	internal enum TextInputSources : int
	{
		TextInputBox = null,
		SetText = null,
		SetTextArray = null,
		TextString = null,
	}

	[DebuggerDisplay("Unicode ({unicode})  '{(char)unicode}'")]
	internal struct TextProcessingElement
	{
		public TextProcessingElementType elementType; //Field offset: 0x0
		public uint unicode; //Field offset: 0x4
		public int stringIndex; //Field offset: 0x8
		public int length; //Field offset: 0xC

	}

	protected static MaterialReference[] m_materialReferences; //Field offset: 0x0
	protected static Dictionary<EntityId, int> m_materialReferenceIndexLookup; //Field offset: 0x8
	protected static TMP_TextProcessingStack<MaterialReference> m_materialReferenceStack; //Field offset: 0x10
	protected static Color32 s_colorWhite; //Field offset: 0x68
	[CompilerGenerated]
	private static Func<uint, TMP_Text, TMP_FontAsset> OnCharacterRequest; //Field offset: 0x70
	[CompilerGenerated]
	private static Func<int, string, TMP_FontAsset> OnFontAssetRequest; //Field offset: 0x78
	[CompilerGenerated]
	private static Func<int, string, Material> OnFontMaterialRequest; //Field offset: 0x80
	[CompilerGenerated]
	private static Func<int, string, TMP_SpriteAsset> OnSpriteAssetRequest; //Field offset: 0x88
	[CompilerGenerated]
	private static Func<int, string, TMP_ColorGradient> OnColorGradientAssetRequest; //Field offset: 0x90
	[CompilerGenerated]
	private static MissingCharacterEventCallback OnMissingCharacter; //Field offset: 0x98
	private static char[] m_htmlTag; //Field offset: 0xA0
	private static RichTextTagAttribute[] m_xmlAttribute; //Field offset: 0xA8
	private static float[] m_attributeParameterValues; //Field offset: 0xB0
	internal static WordWrapState m_SavedWordWrapState; //Field offset: 0xB8
	internal static WordWrapState m_SavedLineState; //Field offset: 0x470
	internal static WordWrapState m_SavedEllipsisState; //Field offset: 0x828
	internal static WordWrapState m_SavedLastValidState; //Field offset: 0xBE0
	internal static WordWrapState m_SavedSoftLineBreakState; //Field offset: 0xF98
	[SerializeField]
	[TextArea(5, 10)]
	protected string m_text; //Field offset: 0xD8
	private bool m_IsTextBackingStringDirty; //Field offset: 0xE0
	[SerializeField]
	protected ITextPreprocessor m_TextPreprocessor; //Field offset: 0xE8
	[SerializeField]
	protected bool m_isRightToLeft; //Field offset: 0xF0
	[SerializeField]
	protected TMP_FontAsset m_fontAsset; //Field offset: 0xF8
	protected TMP_FontAsset m_currentFontAsset; //Field offset: 0x100
	protected bool m_isSDFShader; //Field offset: 0x108
	[SerializeField]
	protected Material m_sharedMaterial; //Field offset: 0x110
	protected Material m_currentMaterial; //Field offset: 0x118
	protected int m_currentMaterialIndex; //Field offset: 0x120
	[SerializeField]
	protected Material[] m_fontSharedMaterials; //Field offset: 0x128
	[SerializeField]
	protected Material m_fontMaterial; //Field offset: 0x130
	[SerializeField]
	protected Material[] m_fontMaterials; //Field offset: 0x138
	protected bool m_isMaterialDirty; //Field offset: 0x140
	[SerializeField]
	protected Color32 m_fontColor32; //Field offset: 0x144
	[SerializeField]
	protected Color m_fontColor; //Field offset: 0x148
	protected Color32 m_underlineColor; //Field offset: 0x158
	protected Color32 m_strikethroughColor; //Field offset: 0x15C
	internal HighlightState m_HighlightState; //Field offset: 0x160
	internal bool m_ConvertToLinearSpace; //Field offset: 0x174
	[SerializeField]
	protected bool m_enableVertexGradient; //Field offset: 0x175
	[SerializeField]
	protected ColorMode m_colorMode; //Field offset: 0x178
	[SerializeField]
	protected VertexGradient m_fontColorGradient; //Field offset: 0x17C
	[SerializeField]
	protected TMP_ColorGradient m_fontColorGradientPreset; //Field offset: 0x1C0
	[SerializeField]
	protected TMP_SpriteAsset m_spriteAsset; //Field offset: 0x1C8
	[SerializeField]
	protected bool m_tintAllSprites; //Field offset: 0x1D0
	protected bool m_tintSprite; //Field offset: 0x1D1
	protected Color32 m_spriteColor; //Field offset: 0x1D4
	[SerializeField]
	protected TMP_StyleSheet m_StyleSheet; //Field offset: 0x1D8
	internal TMP_Style m_TextStyle; //Field offset: 0x1E0
	[SerializeField]
	protected int m_TextStyleHashCode; //Field offset: 0x1E8
	[SerializeField]
	protected bool m_overrideHtmlColors; //Field offset: 0x1EC
	[SerializeField]
	protected Color32 m_faceColor; //Field offset: 0x1F0
	protected Color32 m_outlineColor; //Field offset: 0x1F4
	protected float m_outlineWidth; //Field offset: 0x1F8
	protected Vector3 m_currentEnvMapRotation; //Field offset: 0x1FC
	protected bool m_hasEnvMapProperty; //Field offset: 0x208
	[SerializeField]
	protected float m_fontSize; //Field offset: 0x20C
	protected float m_currentFontSize; //Field offset: 0x210
	[SerializeField]
	protected float m_fontSizeBase; //Field offset: 0x214
	protected TMP_TextProcessingStack<float> m_sizeStack; //Field offset: 0x218
	[SerializeField]
	protected FontWeight m_fontWeight; //Field offset: 0x238
	protected FontWeight m_FontWeightInternal; //Field offset: 0x23C
	protected TMP_TextProcessingStack<FontWeight> m_FontWeightStack; //Field offset: 0x240
	[SerializeField]
	protected bool m_enableAutoSizing; //Field offset: 0x260
	protected float m_maxFontSize; //Field offset: 0x264
	protected float m_minFontSize; //Field offset: 0x268
	protected int m_AutoSizeIterationCount; //Field offset: 0x26C
	protected int m_AutoSizeMaxIterationCount; //Field offset: 0x270
	protected bool m_IsAutoSizePointSizeSet; //Field offset: 0x274
	[SerializeField]
	protected float m_fontSizeMin; //Field offset: 0x278
	[SerializeField]
	protected float m_fontSizeMax; //Field offset: 0x27C
	[SerializeField]
	protected FontStyles m_fontStyle; //Field offset: 0x280
	protected FontStyles m_FontStyleInternal; //Field offset: 0x284
	protected TMP_FontStyleStack m_fontStyleStack; //Field offset: 0x288
	protected bool m_isUsingBold; //Field offset: 0x292
	[SerializeField]
	protected HorizontalAlignmentOptions m_HorizontalAlignment; //Field offset: 0x294
	[SerializeField]
	protected VerticalAlignmentOptions m_VerticalAlignment; //Field offset: 0x298
	[FormerlySerializedAs("m_lineJustification")]
	[SerializeField]
	protected TextAlignmentOptions m_textAlignment; //Field offset: 0x29C
	protected HorizontalAlignmentOptions m_lineJustification; //Field offset: 0x2A0
	protected TMP_TextProcessingStack<HorizontalAlignmentOptions> m_lineJustificationStack; //Field offset: 0x2A8
	protected Vector3[] m_textContainerLocalCorners; //Field offset: 0x2C8
	[SerializeField]
	protected float m_characterSpacing; //Field offset: 0x2D0
	protected float m_cSpacing; //Field offset: 0x2D4
	protected float m_monoSpacing; //Field offset: 0x2D8
	protected bool m_duoSpace; //Field offset: 0x2DC
	[SerializeField]
	private protected float m_characterHorizontalScale; //Field offset: 0x2E0
	[SerializeField]
	protected float m_wordSpacing; //Field offset: 0x2E4
	[SerializeField]
	protected float m_lineSpacing; //Field offset: 0x2E8
	protected float m_lineSpacingDelta; //Field offset: 0x2EC
	protected float m_lineHeight; //Field offset: 0x2F0
	protected bool m_IsDrivenLineSpacing; //Field offset: 0x2F4
	[SerializeField]
	protected float m_lineSpacingMax; //Field offset: 0x2F8
	[SerializeField]
	protected float m_paragraphSpacing; //Field offset: 0x2FC
	[SerializeField]
	protected float m_charWidthMaxAdj; //Field offset: 0x300
	protected float m_charWidthAdjDelta; //Field offset: 0x304
	[FormerlySerializedAs("m_enableWordWrapping")]
	[SerializeField]
	protected TextWrappingModes m_TextWrappingMode; //Field offset: 0x308
	protected bool m_isCharacterWrappingEnabled; //Field offset: 0x30C
	protected bool m_isNonBreakingSpace; //Field offset: 0x30D
	protected bool m_isIgnoringAlignment; //Field offset: 0x30E
	[SerializeField]
	protected float m_wordWrappingRatios; //Field offset: 0x310
	[SerializeField]
	protected TextOverflowModes m_overflowMode; //Field offset: 0x314
	protected int m_firstOverflowCharacterIndex; //Field offset: 0x318
	[SerializeField]
	protected TMP_Text m_linkedTextComponent; //Field offset: 0x320
	[SerializeField]
	internal TMP_Text parentLinkedComponent; //Field offset: 0x328
	protected bool m_isTextTruncated; //Field offset: 0x330
	[SerializeField]
	protected bool m_enableKerning; //Field offset: 0x331
	protected int m_LastBaseGlyphIndex; //Field offset: 0x334
	[SerializeField]
	protected List<OTL_FeatureTag> m_ActiveFontFeatures; //Field offset: 0x338
	[SerializeField]
	protected bool m_enableExtraPadding; //Field offset: 0x340
	[SerializeField]
	protected bool checkPaddingRequired; //Field offset: 0x341
	[SerializeField]
	protected bool m_isRichText; //Field offset: 0x342
	[SerializeField]
	private bool m_EmojiFallbackSupport; //Field offset: 0x343
	[SerializeField]
	protected bool m_parseCtrlCharacters; //Field offset: 0x344
	protected bool m_isOverlay; //Field offset: 0x345
	[SerializeField]
	protected bool m_isOrthographic; //Field offset: 0x346
	[SerializeField]
	protected bool m_isCullingEnabled; //Field offset: 0x347
	protected bool m_isMaskingEnabled; //Field offset: 0x348
	protected bool isMaskUpdateRequired; //Field offset: 0x349
	protected bool m_ignoreCulling; //Field offset: 0x34A
	[SerializeField]
	protected TextureMappingOptions m_horizontalMapping; //Field offset: 0x34C
	[SerializeField]
	protected TextureMappingOptions m_verticalMapping; //Field offset: 0x350
	internal static TMP_TextProcessingStack<WordWrapState> m_EllipsisInsertionCandidateStack; //Field offset: 0x1350
	[SerializeField]
	protected float m_uvLineOffset; //Field offset: 0x354
	protected TextRenderFlags m_renderMode; //Field offset: 0x358
	[SerializeField]
	protected VertexSortingOrder m_geometrySortingOrder; //Field offset: 0x35C
	[SerializeField]
	protected bool m_IsTextObjectScaleStatic; //Field offset: 0x360
	[SerializeField]
	protected bool m_VertexBufferAutoSizeReduction; //Field offset: 0x361
	protected int m_firstVisibleCharacter; //Field offset: 0x364
	protected int m_maxVisibleCharacters; //Field offset: 0x368
	protected int m_maxVisibleWords; //Field offset: 0x36C
	protected int m_maxVisibleLines; //Field offset: 0x370
	[SerializeField]
	protected bool m_useMaxVisibleDescender; //Field offset: 0x374
	[SerializeField]
	protected int m_pageToDisplay; //Field offset: 0x378
	protected bool m_isNewPage; //Field offset: 0x37C
	[SerializeField]
	protected Vector4 m_margin; //Field offset: 0x380
	protected float m_marginLeft; //Field offset: 0x390
	protected float m_marginRight; //Field offset: 0x394
	protected float m_marginWidth; //Field offset: 0x398
	protected float m_marginHeight; //Field offset: 0x39C
	protected float m_width; //Field offset: 0x3A0
	protected TMP_TextInfo m_textInfo; //Field offset: 0x3A8
	protected bool m_havePropertiesChanged; //Field offset: 0x3B0
	[SerializeField]
	protected bool m_isUsingLegacyAnimationComponent; //Field offset: 0x3B1
	protected Transform m_transform; //Field offset: 0x3B8
	protected RectTransform m_rectTransform; //Field offset: 0x3C0
	protected Vector2 m_PreviousRectTransformSize; //Field offset: 0x3C8
	protected Vector2 m_PreviousPivotPosition; //Field offset: 0x3D0
	[CompilerGenerated]
	private bool <autoSizeTextContainer>k__BackingField; //Field offset: 0x3D8
	protected bool m_autoSizeTextContainer; //Field offset: 0x3D9
	protected Mesh m_mesh; //Field offset: 0x3E0
	[SerializeField]
	protected bool m_isVolumetricText; //Field offset: 0x3E8
	[CompilerGenerated]
	private Action<TMP_TextInfo> OnPreRenderText; //Field offset: 0x3F0
	protected TMP_SpriteAnimator m_spriteAnimator; //Field offset: 0x3F8
	protected float m_flexibleHeight; //Field offset: 0x400
	protected float m_flexibleWidth; //Field offset: 0x404
	protected float m_minWidth; //Field offset: 0x408
	protected float m_minHeight; //Field offset: 0x40C
	protected float m_maxWidth; //Field offset: 0x410
	protected float m_maxHeight; //Field offset: 0x414
	protected LayoutElement m_LayoutElement; //Field offset: 0x418
	protected float m_preferredWidth; //Field offset: 0x420
	protected float m_RenderedWidth; //Field offset: 0x424
	protected bool m_isPreferredWidthDirty; //Field offset: 0x428
	protected float m_preferredHeight; //Field offset: 0x42C
	protected float m_RenderedHeight; //Field offset: 0x430
	protected bool m_isPreferredHeightDirty; //Field offset: 0x434
	protected bool m_isCalculatingPreferredValues; //Field offset: 0x435
	protected int m_layoutPriority; //Field offset: 0x438
	protected bool m_isLayoutDirty; //Field offset: 0x43C
	protected bool m_isAwake; //Field offset: 0x43D
	internal bool m_isWaitingOnResourceLoad; //Field offset: 0x43E
	internal TextInputSources m_inputSource; //Field offset: 0x440
	protected float m_fontScaleMultiplier; //Field offset: 0x444
	protected float tag_LineIndent; //Field offset: 0x448
	protected float tag_Indent; //Field offset: 0x44C
	protected TMP_TextProcessingStack<float> m_indentStack; //Field offset: 0x450
	protected bool tag_NoParsing; //Field offset: 0x470
	protected bool m_isTextLayoutPhase; //Field offset: 0x471
	protected Quaternion m_FXRotation; //Field offset: 0x474
	protected Vector3 m_FXScale; //Field offset: 0x484
	internal TextProcessingElement[] m_TextProcessingArray; //Field offset: 0x490
	internal int m_InternalTextProcessingArraySize; //Field offset: 0x498
	private TMP_CharacterInfo[] m_internalCharacterInfo; //Field offset: 0x4A0
	protected int m_totalCharacterCount; //Field offset: 0x4A8
	protected int m_characterCount; //Field offset: 0x4AC
	protected int m_firstCharacterOfLine; //Field offset: 0x4B0
	protected int m_firstVisibleCharacterOfLine; //Field offset: 0x4B4
	protected int m_lastCharacterOfLine; //Field offset: 0x4B8
	protected int m_lastVisibleCharacterOfLine; //Field offset: 0x4BC
	protected int m_lineNumber; //Field offset: 0x4C0
	protected int m_lineVisibleCharacterCount; //Field offset: 0x4C4
	protected int m_lineVisibleSpaceCount; //Field offset: 0x4C8
	protected int m_pageNumber; //Field offset: 0x4CC
	protected float m_PageAscender; //Field offset: 0x4D0
	protected float m_maxTextAscender; //Field offset: 0x4D4
	protected float m_maxCapHeight; //Field offset: 0x4D8
	protected float m_ElementAscender; //Field offset: 0x4DC
	protected float m_ElementDescender; //Field offset: 0x4E0
	protected float m_maxLineAscender; //Field offset: 0x4E4
	protected float m_maxLineDescender; //Field offset: 0x4E8
	protected float m_startOfLineAscender; //Field offset: 0x4EC
	protected float m_startOfLineDescender; //Field offset: 0x4F0
	protected float m_lineOffset; //Field offset: 0x4F4
	protected Extents m_meshExtents; //Field offset: 0x4F8
	protected Color32 m_htmlColor; //Field offset: 0x508
	protected TMP_TextProcessingStack<Color32> m_colorStack; //Field offset: 0x510
	protected TMP_TextProcessingStack<Color32> m_underlineColorStack; //Field offset: 0x530
	protected TMP_TextProcessingStack<Color32> m_strikethroughColorStack; //Field offset: 0x550
	protected TMP_TextProcessingStack<HighlightState> m_HighlightStateStack; //Field offset: 0x570
	protected TMP_ColorGradient m_colorGradientPreset; //Field offset: 0x5A0
	protected TMP_TextProcessingStack<TMP_ColorGradient> m_colorGradientStack; //Field offset: 0x5A8
	protected bool m_colorGradientPresetIsTinted; //Field offset: 0x5D0
	protected float m_tabSpacing; //Field offset: 0x5D4
	protected float m_spacing; //Field offset: 0x5D8
	protected TMP_TextProcessingStack<int>[] m_TextStyleStacks; //Field offset: 0x5E0
	protected int m_TextStyleStackDepth; //Field offset: 0x5E8
	protected TMP_TextProcessingStack<int> m_ItalicAngleStack; //Field offset: 0x5F0
	protected int m_ItalicAngle; //Field offset: 0x610
	protected TMP_TextProcessingStack<int> m_actionStack; //Field offset: 0x618
	protected float m_padding; //Field offset: 0x638
	protected float m_baselineOffset; //Field offset: 0x63C
	protected TMP_TextProcessingStack<float> m_baselineOffsetStack; //Field offset: 0x640
	protected float m_xAdvance; //Field offset: 0x660
	protected TMP_TextElementType m_textElementType; //Field offset: 0x664
	protected TMP_TextElement m_cached_TextElement; //Field offset: 0x668
	protected SpecialCharacter m_Ellipsis; //Field offset: 0x670
	protected SpecialCharacter m_Underline; //Field offset: 0x690
	protected TMP_SpriteAsset m_defaultSpriteAsset; //Field offset: 0x6B0
	protected TMP_SpriteAsset m_currentSpriteAsset; //Field offset: 0x6B8
	protected int m_spriteCount; //Field offset: 0x6C0
	protected int m_spriteIndex; //Field offset: 0x6C4
	protected int m_spriteAnimationID; //Field offset: 0x6C8
	protected bool m_ignoreActiveState; //Field offset: 0x6CC
	private TextBackingContainer m_TextBackingArray; //Field offset: 0x6D0
	private readonly decimal[] k_Power; //Field offset: 0x6E0
	private static ProfilerMarker k_ParseTextMarker; //Field offset: 0x1728
	private static ProfilerMarker k_InsertNewLineMarker; //Field offset: 0x1730
	protected static Vector2 k_LargePositiveVector2; //Field offset: 0x1738
	protected static Vector2 k_LargeNegativeVector2; //Field offset: 0x1740
	protected static float k_LargePositiveFloat; //Field offset: 0x1748
	protected static float k_LargeNegativeFloat; //Field offset: 0x174C
	protected static int k_LargePositiveInt; //Field offset: 0x1750
	protected static int k_LargeNegativeInt; //Field offset: 0x1754

	public static event Func<uint, TMP_Text, TMP_FontAsset> OnCharacterRequest
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static event Func<int, string, TMP_ColorGradient> OnColorGradientAssetRequest
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static event Func<int, string, TMP_FontAsset> OnFontAssetRequest
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static event Func<int, string, Material> OnFontMaterialRequest
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static event MissingCharacterEventCallback OnMissingCharacter
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public virtual event Action<TMP_TextInfo> OnPreRenderText
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public static event Func<int, string, TMP_SpriteAsset> OnSpriteAssetRequest
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public TextAlignmentOptions alignment
	{
		 get { } //Length: 16
		 set { } //Length: 68
	}

	public float alpha
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public virtual bool autoSizeTextContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Bounds bounds
	{
		 get { } //Length: 176
	}

	public float characterHorizontalScale
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public float characterSpacing
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public float characterWidthAdjustment
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public override Color color
	{
		 get { } //Length: 20
		 set { } //Length: 120
	}

	public VertexGradient colorGradient
	{
		 get { } //Length: 24
		 set { } //Length: 44
	}

	public TMP_ColorGradient colorGradientPreset
	{
		 get { } //Length: 8
		 set { } //Length: 52
	}

	public bool emojiFallbackSupport
	{
		 get { } //Length: 8
		 set { } //Length: 80
	}

	public bool enableAutoSizing
	{
		 get { } //Length: 8
		 set { } //Length: 72
	}

	public bool enableCulling
	{
		 get { } //Length: 8
		 set { } //Length: 60
	}

	[Obsolete("The \"enableKerning\" property has been deprecated. Use the \"fontFeatures\" property to control what features are enabled on the text component.")]
	public bool enableKerning
	{
		 get { } //Length: 88
		 set { } //Length: 344
	}

	public bool enableVertexGradient
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	[Obsolete("The enabledWordWrapping property is now obsolete. Please use the textWrappingMode property instead.")]
	public bool enableWordWrapping
	{
		 get { } //Length: 20
		 set { } //Length: 80
	}

	public bool extraPadding
	{
		 get { } //Length: 8
		 set { } //Length: 80
	}

	public Color32 faceColor
	{
		 get { } //Length: 196
		 set { } //Length: 132
	}

	public int firstOverflowCharacterIndex
	{
		 get { } //Length: 8
	}

	public int firstVisibleCharacter
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public float flexibleHeight
	{
		 get { } //Length: 8
	}

	public float flexibleWidth
	{
		 get { } //Length: 8
	}

	public TMP_FontAsset font
	{
		 get { } //Length: 8
		 set { } //Length: 216
	}

	public List<OTL_FeatureTag> fontFeatures
	{
		 get { } //Length: 8
		 set { } //Length: 80
	}

	public Material fontMaterial
	{
		 get { } //Length: 20
		 set { } //Length: 276
	}

	public virtual Material[] fontMaterials
	{
		 get { } //Length: 20
		 set { } //Length: 76
	}

	public virtual Material fontSharedMaterial
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public virtual Material[] fontSharedMaterials
	{
		 get { } //Length: 16
		 set { } //Length: 76
	}

	public float fontSize
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public float fontSizeMax
	{
		 get { } //Length: 8
		 set { } //Length: 68
	}

	public float fontSizeMin
	{
		 get { } //Length: 8
		 set { } //Length: 68
	}

	public FontStyles fontStyle
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public FontWeight fontWeight
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public VertexSortingOrder geometrySortingOrder
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public bool havePropertiesChanged
	{
		 get { } //Length: 8
		 set { } //Length: 40
	}

	public HorizontalAlignmentOptions horizontalAlignment
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public TextureMappingOptions horizontalMapping
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public bool ignoreVisibility
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public bool isOrthographic
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public bool isOverlay
	{
		 get { } //Length: 8
		 set { } //Length: 80
	}

	public bool isRightToLeftText
	{
		 get { } //Length: 8
		 set { } //Length: 80
	}

	public bool isTextObjectScaleStatic
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public bool isTextOverflowing
	{
		 get { } //Length: 16
	}

	public bool isTextTruncated
	{
		 get { } //Length: 8
	}

	public bool isUsingBold
	{
		 get { } //Length: 8
	}

	public bool isUsingLegacyAnimationComponent
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool isVolumetricText
	{
		 get { } //Length: 8
		 set { } //Length: 104
	}

	protected LayoutElement layoutElement
	{
		 get { } //Length: 160
	}

	public int layoutPriority
	{
		 get { } //Length: 8
	}

	public float lineSpacing
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public float lineSpacingAdjustment
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public TMP_Text linkedTextComponent
	{
		 get { } //Length: 8
		 set { } //Length: 272
	}

	public float mappingUvLineOffset
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public virtual Vector4 margin
	{
		 get { } //Length: 20
		 set { } //Length: 152
	}

	public float maxHeight
	{
		 get { } //Length: 8
	}

	public int maxVisibleCharacters
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public int maxVisibleLines
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public int maxVisibleWords
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public float maxWidth
	{
		 get { } //Length: 8
	}

	public virtual Mesh mesh
	{
		 get { } //Length: 8
	}

	public float minHeight
	{
		 get { } //Length: 8
	}

	public float minWidth
	{
		 get { } //Length: 8
	}

	public Color32 outlineColor
	{
		 get { } //Length: 196
		 set { } //Length: 112
	}

	public float outlineWidth
	{
		 get { } //Length: 188
		 set { } //Length: 88
	}

	public TextOverflowModes overflowMode
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public bool overrideColorTags
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public int pageToDisplay
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public float paragraphSpacing
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public bool parseCtrlCharacters
	{
		 get { } //Length: 8
		 set { } //Length: 80
	}

	public float pixelsPerUnit
	{
		 get { } //Length: 288
	}

	public virtual float preferredHeight
	{
		 get { } //Length: 24
	}

	public virtual float preferredWidth
	{
		 get { } //Length: 24
	}

	public RectTransform rectTransform
	{
		 get { } //Length: 160
	}

	public virtual float renderedHeight
	{
		 get { } //Length: 36
	}

	public virtual float renderedWidth
	{
		 get { } //Length: 36
	}

	public TextRenderFlags renderMode
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	public bool richText
	{
		 get { } //Length: 8
		 set { } //Length: 80
	}

	protected TMP_SpriteAnimator spriteAnimator
	{
		 get { } //Length: 272
	}

	public TMP_SpriteAsset spriteAsset
	{
		 get { } //Length: 8
		 set { } //Length: 72
	}

	public TMP_StyleSheet styleSheet
	{
		 get { } //Length: 8
		 set { } //Length: 72
	}

	public virtual string text
	{
		 get { } //Length: 20
		 set { } //Length: 164
	}

	public Bounds textBounds
	{
		 get { } //Length: 68
	}

	public TMP_TextInfo textInfo
	{
		 get { } //Length: 116
	}

	public ITextPreprocessor textPreprocessor
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TMP_Style textStyle
	{
		 get { } //Length: 88
		 set { } //Length: 92
	}

	public TextWrappingModes textWrappingMode
	{
		 get { } //Length: 8
		 set { } //Length: 80
	}

	public bool tintAllSprites
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public Transform transform
	{
		 get { } //Length: 160
	}

	public bool useMaxVisibleDescender
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public bool vertexBufferAutoSizeReduction
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public VerticalAlignmentOptions verticalAlignment
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public TextureMappingOptions verticalMapping
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	public float wordSpacing
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public float wordWrappingRatios
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	private static TMP_Text() { }

	protected TMP_Text() { }

	[CompilerGenerated]
	public static void add_OnCharacterRequest(Func<uint, TMP_Text, TMP_FontAsset> value) { }

	[CompilerGenerated]
	public static void add_OnColorGradientAssetRequest(Func<int, string, TMP_ColorGradient> value) { }

	[CompilerGenerated]
	public static void add_OnFontAssetRequest(Func<int, string, TMP_FontAsset> value) { }

	[CompilerGenerated]
	public static void add_OnFontMaterialRequest(Func<int, string, Material> value) { }

	[CompilerGenerated]
	public static void add_OnMissingCharacter(MissingCharacterEventCallback value) { }

	[CompilerGenerated]
	public virtual void add_OnPreRenderText(Action<TMP_TextInfo> value) { }

	[CompilerGenerated]
	public static void add_OnSpriteAssetRequest(Func<int, string, TMP_SpriteAsset> value) { }

	private void AddFloatToInternalTextBackingArray(float value, int padding, int precision, ref int writeIndex) { }

	private void AddIntegerToInternalTextBackingArray(double number, int padding, ref int writeIndex) { }

	protected void AdjustLineOffset(int startIndex, int endIndex, float offset) { }

	protected virtual Vector2 CalculatePreferredValues(ref float fontSize, Vector2 marginSize, bool isTextAutoSizingEnabled, TextWrappingModes textWrapMode) { }

	public virtual void ClearMesh(bool uploadGeometry) { }

	public virtual void ClearMesh() { }

	public virtual void ComputeMarginSize() { }

	protected float ConvertToFloat(char[] chars, int startIndex, int length, out int lastIndex) { }

	protected float ConvertToFloat(char[] chars, int startIndex, int length) { }

	protected virtual Material CreateMaterialInstance(Material source) { }

	public override void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale) { }

	public override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha) { }

	protected virtual void DestroySubMeshObjects() { }

	protected void DoMissingGlyphCallback(int unicode, int stringIndex, TMP_FontAsset fontAsset) { }

	protected virtual void DrawTextHighlight(Vector3 start, Vector3 end, ref int index, Color32 highlightColor) { }

	protected virtual void DrawUnderlineMesh(Vector3 start, Vector3 end, ref int index, float startScale, float endScale, float maxScale, float sdfScale, Color32 underlineColor) { }

	protected virtual void FillCharacterVertexBuffers(int i, bool isVolumetric) { }

	protected virtual void FillCharacterVertexBuffers(int i) { }

	protected virtual void FillSpriteVertexBuffers(int i) { }

	public virtual void ForceMeshUpdate(bool ignoreActiveState = null, bool forceTextReparsing = null) { }

	public TextAlignmentOptions get_alignment() { }

	public float get_alpha() { }

	[CompilerGenerated]
	public virtual bool get_autoSizeTextContainer() { }

	public Bounds get_bounds() { }

	public float get_characterHorizontalScale() { }

	public float get_characterSpacing() { }

	public float get_characterWidthAdjustment() { }

	public override Color get_color() { }

	public VertexGradient get_colorGradient() { }

	public TMP_ColorGradient get_colorGradientPreset() { }

	public bool get_emojiFallbackSupport() { }

	public bool get_enableAutoSizing() { }

	public bool get_enableCulling() { }

	public bool get_enableKerning() { }

	public bool get_enableVertexGradient() { }

	public bool get_enableWordWrapping() { }

	public bool get_extraPadding() { }

	public Color32 get_faceColor() { }

	public int get_firstOverflowCharacterIndex() { }

	public int get_firstVisibleCharacter() { }

	public float get_flexibleHeight() { }

	public float get_flexibleWidth() { }

	public TMP_FontAsset get_font() { }

	public List<OTL_FeatureTag> get_fontFeatures() { }

	public Material get_fontMaterial() { }

	public virtual Material[] get_fontMaterials() { }

	public virtual Material get_fontSharedMaterial() { }

	public virtual Material[] get_fontSharedMaterials() { }

	public float get_fontSize() { }

	public float get_fontSizeMax() { }

	public float get_fontSizeMin() { }

	public FontStyles get_fontStyle() { }

	public FontWeight get_fontWeight() { }

	public VertexSortingOrder get_geometrySortingOrder() { }

	public bool get_havePropertiesChanged() { }

	public HorizontalAlignmentOptions get_horizontalAlignment() { }

	public TextureMappingOptions get_horizontalMapping() { }

	public bool get_ignoreVisibility() { }

	public bool get_isOrthographic() { }

	public bool get_isOverlay() { }

	public bool get_isRightToLeftText() { }

	public bool get_isTextObjectScaleStatic() { }

	public bool get_isTextOverflowing() { }

	public bool get_isTextTruncated() { }

	public bool get_isUsingBold() { }

	public bool get_isUsingLegacyAnimationComponent() { }

	public bool get_isVolumetricText() { }

	protected LayoutElement get_layoutElement() { }

	public int get_layoutPriority() { }

	public float get_lineSpacing() { }

	public float get_lineSpacingAdjustment() { }

	public TMP_Text get_linkedTextComponent() { }

	public float get_mappingUvLineOffset() { }

	public virtual Vector4 get_margin() { }

	public float get_maxHeight() { }

	public int get_maxVisibleCharacters() { }

	public int get_maxVisibleLines() { }

	public int get_maxVisibleWords() { }

	public float get_maxWidth() { }

	public virtual Mesh get_mesh() { }

	public float get_minHeight() { }

	public float get_minWidth() { }

	public Color32 get_outlineColor() { }

	public float get_outlineWidth() { }

	public TextOverflowModes get_overflowMode() { }

	public bool get_overrideColorTags() { }

	public int get_pageToDisplay() { }

	public float get_paragraphSpacing() { }

	public bool get_parseCtrlCharacters() { }

	public float get_pixelsPerUnit() { }

	public virtual float get_preferredHeight() { }

	public virtual float get_preferredWidth() { }

	public RectTransform get_rectTransform() { }

	public virtual float get_renderedHeight() { }

	public virtual float get_renderedWidth() { }

	public TextRenderFlags get_renderMode() { }

	public bool get_richText() { }

	protected TMP_SpriteAnimator get_spriteAnimator() { }

	public TMP_SpriteAsset get_spriteAsset() { }

	public TMP_StyleSheet get_styleSheet() { }

	public virtual string get_text() { }

	public Bounds get_textBounds() { }

	public TMP_TextInfo get_textInfo() { }

	public ITextPreprocessor get_textPreprocessor() { }

	public TMP_Style get_textStyle() { }

	public TextWrappingModes get_textWrappingMode() { }

	public bool get_tintAllSprites() { }

	public Transform get_transform() { }

	public bool get_useMaxVisibleDescender() { }

	public bool get_vertexBufferAutoSizeReduction() { }

	public VerticalAlignmentOptions get_verticalAlignment() { }

	public TextureMappingOptions get_verticalMapping() { }

	public float get_wordSpacing() { }

	public float get_wordWrappingRatios() { }

	private int GetAttributeParameters(char[] chars, int startIndex, int length, ref float[] parameters) { }

	internal virtual Rect GetCanvasSpaceClippingRect() { }

	protected virtual Bounds GetCompoundBounds() { }

	protected void GetEllipsisSpecialCharacter(TMP_FontAsset fontAsset) { }

	protected TMP_FontAsset GetFontAssetForWeight(int fontWeight) { }

	private int GetMarkupTagHashCode(TextBackingContainer styleDefinition, int readIndex) { }

	private int GetMarkupTagHashCode(uint[] styleDefinition, int readIndex) { }

	protected virtual Material GetMaterial(Material mat) { }

	protected virtual Material[] GetMaterials(Material[] mats) { }

	protected virtual float GetPaddingForMaterial(Material mat) { }

	protected virtual float GetPaddingForMaterial() { }

	public virtual string GetParsedText() { }

	private float GetPreferredHeight(Vector2 margin) { }

	protected float GetPreferredHeight() { }

	public Vector2 GetPreferredValues(string text) { }

	public Vector2 GetPreferredValues() { }

	public Vector2 GetPreferredValues(string text, float width, float height) { }

	public Vector2 GetPreferredValues(float width, float height) { }

	protected float GetPreferredWidth() { }

	private float GetPreferredWidth(Vector2 margin, TextWrappingModes wrapMode) { }

	private float GetPreferredWidth(Vector2 margin) { }

	private float GetRenderedHeight() { }

	protected float GetRenderedHeight(bool onlyVisibleCharacters) { }

	public Vector2 GetRenderedValues(bool onlyVisibleCharacters) { }

	public Vector2 GetRenderedValues() { }

	private float GetRenderedWidth() { }

	protected float GetRenderedWidth(bool onlyVisibleCharacters) { }

	protected virtual Material[] GetSharedMaterials() { }

	protected void GetSpecialCharacters(TMP_FontAsset fontAsset) { }

	private TMP_Style GetStyle(int hashCode) { }

	private int GetStyleHashCode(ref TextBackingContainer text, int index, out int closeIndex) { }

	private int GetStyleHashCode(ref uint[] text, int index, out int closeIndex) { }

	protected Bounds GetTextBounds() { }

	protected Bounds GetTextBounds(bool onlyVisibleCharacters) { }

	protected virtual Vector3[] GetTextContainerLocalCorners() { }

	internal TMP_TextElement GetTextElement(uint unicode, TMP_FontAsset fontAsset, FontStyles fontStyle, FontWeight fontWeight, out bool isUsingAlternativeTypeface) { }

	public virtual TMP_TextInfo GetTextInfo(string text) { }

	protected void GetUnderlineSpecialCharacter(TMP_FontAsset fontAsset) { }

	private uint GetUTF16(uint[] text, int i) { }

	private uint GetUTF16(TextBackingContainer text, int i) { }

	private uint GetUTF32(uint[] text, int i) { }

	private uint GetUTF32(TextBackingContainer text, int i) { }

	protected Color32 HexCharsToColor(char[] hexChars, int startIndex, int length) { }

	protected Color32 HexCharsToColor(char[] hexChars, int tagCount) { }

	protected uint HexToInt(char hex) { }

	private void InsertClosingStyleTag(ref TextProcessingElement[] charBuffer, ref int writeIndex) { }

	private void InsertClosingTextStyle(TMP_Style style, ref TextProcessingElement[] charBuffer, ref int writeIndex) { }

	internal void InsertNewLine(int i, float baseScale, float currentElementScale, float currentEmScale, float boldSpacingAdjustment, float characterSpacingAdjustment, float width, float lineGap, ref bool isMaxVisibleDescenderSet, ref float maxVisibleDescender) { }

	private void InsertOpeningStyleTag(TMP_Style style, ref TextProcessingElement[] charBuffer, ref int writeIndex) { }

	private void InsertOpeningTextStyle(TMP_Style style, ref TextProcessingElement[] charBuffer, ref int writeIndex) { }

	private void InsertTextStyleInTextProcessingArray(ref TextProcessingElement[] charBuffer, ref int writeIndex, uint[] styleDefinition) { }

	protected virtual void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale) { }

	protected virtual void InternalCrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha) { }

	private string InternalTextBackingArrayToString() { }

	internal virtual void InternalUpdate() { }

	internal bool IsSelfOrLinkedAncestor(TMP_Text targetTextComponent) { }

	private bool IsValidUTF16(TextBackingContainer text, int index) { }

	private bool IsValidUTF32(TextBackingContainer text, int index) { }

	protected void LoadDefaultSettings() { }

	protected virtual void LoadFontAsset() { }

	protected float PackUV(float x, float y) { }

	protected Vector2 PackUV(float x, float y, float scale) { }

	protected void ParseInputText() { }

	private void PopulateTextBackingArray(char[] sourceText, int start, int length) { }

	private void PopulateTextBackingArray(StringBuilder sourceText, int start, int length) { }

	private void PopulateTextBackingArray(string sourceText, int start, int length) { }

	private void PopulateTextBackingArray(string sourceText) { }

	private void PopulateTextProcessingArray() { }

	internal void ReleaseLinkedTextComponent(TMP_Text targetTextComponent) { }

	[CompilerGenerated]
	public static void remove_OnCharacterRequest(Func<uint, TMP_Text, TMP_FontAsset> value) { }

	[CompilerGenerated]
	public static void remove_OnColorGradientAssetRequest(Func<int, string, TMP_ColorGradient> value) { }

	[CompilerGenerated]
	public static void remove_OnFontAssetRequest(Func<int, string, TMP_FontAsset> value) { }

	[CompilerGenerated]
	public static void remove_OnFontMaterialRequest(Func<int, string, Material> value) { }

	[CompilerGenerated]
	public static void remove_OnMissingCharacter(MissingCharacterEventCallback value) { }

	[CompilerGenerated]
	public virtual void remove_OnPreRenderText(Action<TMP_TextInfo> value) { }

	[CompilerGenerated]
	public static void remove_OnSpriteAssetRequest(Func<int, string, TMP_SpriteAsset> value) { }

	private void ReplaceClosingStyleTag(ref TextProcessingElement[] charBuffer, ref int writeIndex) { }

	private bool ReplaceOpeningStyleTag(ref uint[] sourceText, int srcIndex, out int srcOffset, ref TextProcessingElement[] charBuffer, ref int writeIndex) { }

	private bool ReplaceOpeningStyleTag(ref TextBackingContainer sourceText, int srcIndex, out int srcOffset, ref TextProcessingElement[] charBuffer, ref int writeIndex) { }

	protected void ReplaceTagWithCharacter(int[] chars, int insertionIndex, int tagLength, char c) { }

	private void ResizeInternalArray(ref T[] array) { }

	private void ResizeInternalArray(ref T[] array, int size) { }

	protected void ResizeLineExtents(int size) { }

	internal int RestoreWordWrappingState(ref WordWrapState state) { }

	protected virtual void SaveGlyphVertexInfo(float padding, float style_padding, Color32 vertexColor) { }

	protected virtual void SaveSpriteVertexInfo(Color32 vertexColor) { }

	internal void SaveWordWrappingState(ref WordWrapState state, int index, int count) { }

	public void set_alignment(TextAlignmentOptions value) { }

	public void set_alpha(float value) { }

	[CompilerGenerated]
	public virtual void set_autoSizeTextContainer(bool value) { }

	public void set_characterHorizontalScale(float value) { }

	public void set_characterSpacing(float value) { }

	public void set_characterWidthAdjustment(float value) { }

	public override void set_color(Color value) { }

	public void set_colorGradient(VertexGradient value) { }

	public void set_colorGradientPreset(TMP_ColorGradient value) { }

	public void set_emojiFallbackSupport(bool value) { }

	public void set_enableAutoSizing(bool value) { }

	public void set_enableCulling(bool value) { }

	public void set_enableKerning(bool value) { }

	public void set_enableVertexGradient(bool value) { }

	public void set_enableWordWrapping(bool value) { }

	public void set_extraPadding(bool value) { }

	public void set_faceColor(Color32 value) { }

	public void set_firstVisibleCharacter(int value) { }

	public void set_font(TMP_FontAsset value) { }

	public void set_fontFeatures(List<OTL_FeatureTag> value) { }

	public void set_fontMaterial(Material value) { }

	public virtual void set_fontMaterials(Material[] value) { }

	public virtual void set_fontSharedMaterial(Material value) { }

	public virtual void set_fontSharedMaterials(Material[] value) { }

	public void set_fontSize(float value) { }

	public void set_fontSizeMax(float value) { }

	public void set_fontSizeMin(float value) { }

	public void set_fontStyle(FontStyles value) { }

	public void set_fontWeight(FontWeight value) { }

	public void set_geometrySortingOrder(VertexSortingOrder value) { }

	public void set_havePropertiesChanged(bool value) { }

	public void set_horizontalAlignment(HorizontalAlignmentOptions value) { }

	public void set_horizontalMapping(TextureMappingOptions value) { }

	public void set_ignoreVisibility(bool value) { }

	public void set_isOrthographic(bool value) { }

	public void set_isOverlay(bool value) { }

	public void set_isRightToLeftText(bool value) { }

	public void set_isTextObjectScaleStatic(bool value) { }

	public void set_isUsingLegacyAnimationComponent(bool value) { }

	public void set_isVolumetricText(bool value) { }

	public void set_lineSpacing(float value) { }

	public void set_lineSpacingAdjustment(float value) { }

	public void set_linkedTextComponent(TMP_Text value) { }

	public void set_mappingUvLineOffset(float value) { }

	public virtual void set_margin(Vector4 value) { }

	public void set_maxVisibleCharacters(int value) { }

	public void set_maxVisibleLines(int value) { }

	public void set_maxVisibleWords(int value) { }

	public void set_outlineColor(Color32 value) { }

	public void set_outlineWidth(float value) { }

	public void set_overflowMode(TextOverflowModes value) { }

	public void set_overrideColorTags(bool value) { }

	public void set_pageToDisplay(int value) { }

	public void set_paragraphSpacing(float value) { }

	public void set_parseCtrlCharacters(bool value) { }

	public void set_renderMode(TextRenderFlags value) { }

	public void set_richText(bool value) { }

	public void set_spriteAsset(TMP_SpriteAsset value) { }

	public void set_styleSheet(TMP_StyleSheet value) { }

	public virtual void set_text(string value) { }

	public void set_textPreprocessor(ITextPreprocessor value) { }

	public void set_textStyle(TMP_Style value) { }

	public void set_textWrappingMode(TextWrappingModes value) { }

	public void set_tintAllSprites(bool value) { }

	public void set_useMaxVisibleDescender(bool value) { }

	public void set_vertexBufferAutoSizeReduction(bool value) { }

	public void set_verticalAlignment(VerticalAlignmentOptions value) { }

	public void set_verticalMapping(TextureMappingOptions value) { }

	public void set_wordSpacing(float value) { }

	public void set_wordWrappingRatios(float value) { }

	protected virtual void SetActiveSubMeshes(bool state) { }

	internal virtual int SetArraySizes(TextProcessingElement[] unicodeChars) { }

	public void SetCharArray(char[] sourceText) { }

	public void SetCharArray(char[] sourceText, int start, int length) { }

	protected virtual void SetCulling() { }

	private void SetCurrentFontMaterialFromAttributes(RichTextTagAttribute[] attributes) { }

	protected virtual void SetFaceColor(Color32 color) { }

	protected virtual void SetFontBaseMaterial(Material mat) { }

	protected virtual void SetOutlineColor(Color32 color) { }

	protected virtual void SetOutlineThickness(float thickness) { }

	protected virtual void SetShaderDepth() { }

	protected virtual void SetSharedMaterial(Material mat) { }

	protected virtual void SetSharedMaterials(Material[] materials) { }

	public void SetText(char[] sourceText, int start, int length) { }

	public void SetText(char[] sourceText) { }

	private void SetText(StringBuilder sourceText, int start, int length) { }

	[Obsolete("Use the SetText(string) function instead.")]
	public void SetText(string sourceText, bool syncTextInputBox = null) { }

	public void SetText(StringBuilder sourceText) { }

	public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7) { }

	public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6) { }

	public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5) { }

	public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4) { }

	public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3) { }

	public void SetText(string sourceText, float arg0, float arg1, float arg2) { }

	public void SetText(string sourceText) { }

	public void SetText(string sourceText, float arg0, float arg1) { }

	public void SetText(string sourceText, float arg0) { }

	private void SetTextInternal(string sourceText) { }

	protected void SetTextSortingOrder(int[] order) { }

	protected void SetTextSortingOrder(VertexSortingOrder order) { }

	protected void SetVertexColorGradient(TMP_ColorGradient gradient) { }

	public virtual void SetVertices(Vector3[] vertices) { }

	private bool TryLoadAsset(int assetHashCode, string assetName, string defaultResourcePath, Func<int, string, TAsset> assetRequest, out TAsset asset) { }

	internal virtual void UpdateCulling() { }

	public virtual void UpdateGeometry(Mesh mesh, int index) { }

	public virtual void UpdateMeshPadding() { }

	public virtual void UpdateVertexData() { }

	public virtual void UpdateVertexData(TMP_VertexDataUpdateFlags flags) { }

	internal bool ValidateHtmlTag(TextProcessingElement[] chars, int startIndex, out int endIndex) { }

}

