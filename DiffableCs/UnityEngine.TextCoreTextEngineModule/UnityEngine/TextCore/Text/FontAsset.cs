namespace UnityEngine.TextCore.Text;

[ExcludeFromPreset]
[NativeHeader("Modules/TextCoreTextEngine/Native/FontAsset.h")]
public class FontAsset : TextAsset
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GlyphPairAdjustmentRecord, uint> <>9__24_0; //Field offset: 0x8
		public static Func<GlyphPairAdjustmentRecord, uint> <>9__24_1; //Field offset: 0x10
		public static Func<MarkToBaseAdjustmentRecord, uint> <>9__25_0; //Field offset: 0x18
		public static Func<MarkToBaseAdjustmentRecord, uint> <>9__25_1; //Field offset: 0x20
		public static Func<MarkToMarkAdjustmentRecord, uint> <>9__26_0; //Field offset: 0x28
		public static Func<MarkToMarkAdjustmentRecord, uint> <>9__26_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal uint <SortGlyphPairAdjustmentRecords>b__24_0(GlyphPairAdjustmentRecord s) { }

		internal uint <SortGlyphPairAdjustmentRecords>b__24_1(GlyphPairAdjustmentRecord s) { }

		internal uint <SortMarkToBaseAdjustmentRecords>b__25_0(MarkToBaseAdjustmentRecord s) { }

		internal uint <SortMarkToBaseAdjustmentRecords>b__25_1(MarkToBaseAdjustmentRecord s) { }

		internal uint <SortMarkToMarkAdjustmentRecords>b__26_0(MarkToMarkAdjustmentRecord s) { }

		internal uint <SortMarkToMarkAdjustmentRecords>b__26_1(MarkToMarkAdjustmentRecord s) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Character, uint> <>9__177_0; //Field offset: 0x8
		public static Func<Glyph, uint> <>9__178_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal uint <SortCharacterTable>b__177_0(Character c) { }

		internal uint <SortGlyphTable>b__178_0(Glyph c) { }

	}

	private static readonly List<WeakReference<FontAsset>> s_CallbackInstances; //Field offset: 0x0
	private static ProfilerMarker k_ReadFontAssetDefinitionMarker; //Field offset: 0x8
	private static ProfilerMarker k_AddSynthesizedCharactersMarker; //Field offset: 0x10
	private static ProfilerMarker k_TryAddGlyphMarker; //Field offset: 0x18
	private static ProfilerMarker k_TryAddCharacterMarker; //Field offset: 0x20
	private static ProfilerMarker k_TryAddCharactersMarker; //Field offset: 0x28
	private static ProfilerMarker k_UpdateLigatureSubstitutionRecordsMarker; //Field offset: 0x30
	private static ProfilerMarker k_UpdateGlyphAdjustmentRecordsMarker; //Field offset: 0x38
	private static ProfilerMarker k_UpdateDiacriticalMarkAdjustmentRecordsMarker; //Field offset: 0x40
	private static ProfilerMarker k_ClearFontAssetDataMarker; //Field offset: 0x48
	private static ProfilerMarker k_UpdateFontAssetDataMarker; //Field offset: 0x50
	private static string s_DefaultMaterialSuffix; //Field offset: 0x58
	private static HashSet<EntityId> k_SearchedFontAssetLookup; //Field offset: 0x60
	private static List<FontAsset> k_FontAssets_FontFeaturesUpdateQueue; //Field offset: 0x68
	private static HashSet<EntityId> k_FontAssets_FontFeaturesUpdateQueueLookup; //Field offset: 0x70
	private static List<FontAsset> k_FontAssets_KerningUpdateQueue; //Field offset: 0x78
	private static HashSet<EntityId> k_FontAssets_KerningUpdateQueueLookup; //Field offset: 0x80
	private static List<Texture2D> k_FontAssets_AtlasTexturesUpdateQueue; //Field offset: 0x88
	private static HashSet<EntityId> k_FontAssets_AtlasTexturesUpdateQueueLookup; //Field offset: 0x90
	internal static uint[] k_GlyphIndexArray; //Field offset: 0x98
	private static HashSet<EntityId> visitedFontAssets; //Field offset: 0xA0
	[SerializeField]
	internal string m_SourceFontFileGUID; //Field offset: 0x40
	[SerializeField]
	internal bool m_ShowObsoleteProperties; //Field offset: 0x48
	[SerializeField]
	internal FontAssetCreationEditorSettings m_fontAssetCreationEditorSettings; //Field offset: 0x50
	[SerializeField]
	private Font m_SourceFontFile; //Field offset: 0xA8
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal string m_SourceFontFilePath; //Field offset: 0xB0
	[SerializeField]
	private AtlasPopulationMode m_AtlasPopulationMode; //Field offset: 0xB8
	[SerializeField]
	internal bool InternalDynamicOS; //Field offset: 0xBC
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal bool IsEditorFont; //Field offset: 0xBD
	[SerializeField]
	internal FaceInfo m_FaceInfo; //Field offset: 0xC0
	private int m_FamilyNameHashCode; //Field offset: 0x120
	private int m_StyleNameHashCode; //Field offset: 0x124
	[Nullable(1)]
	[SerializeField]
	internal List<Glyph> m_GlyphTable; //Field offset: 0x128
	internal Dictionary<uint, Glyph> m_GlyphLookupDictionary; //Field offset: 0x130
	[SerializeField]
	internal List<Character> m_CharacterTable; //Field offset: 0x138
	internal Texture2D m_AtlasTexture; //Field offset: 0x140
	[SerializeField]
	internal Texture2D[] m_AtlasTextures; //Field offset: 0x148
	[SerializeField]
	internal int m_AtlasTextureIndex; //Field offset: 0x150
	[SerializeField]
	private bool m_IsMultiAtlasTexturesEnabled; //Field offset: 0x154
	[SerializeField]
	private bool m_GetFontFeatures; //Field offset: 0x155
	[SerializeField]
	private bool m_ClearDynamicDataOnBuild; //Field offset: 0x156
	[SerializeField]
	internal int m_AtlasWidth; //Field offset: 0x158
	[SerializeField]
	internal int m_AtlasHeight; //Field offset: 0x15C
	[SerializeField]
	internal int m_AtlasPadding; //Field offset: 0x160
	[SerializeField]
	internal GlyphRenderMode m_AtlasRenderMode; //Field offset: 0x164
	[SerializeField]
	private List<GlyphRect> m_UsedGlyphRects; //Field offset: 0x168
	[SerializeField]
	private List<GlyphRect> m_FreeGlyphRects; //Field offset: 0x170
	[SerializeField]
	internal FontFeatureTable m_FontFeatureTable; //Field offset: 0x178
	[SerializeField]
	internal bool m_ShouldReimportFontFeatures; //Field offset: 0x180
	[SerializeField]
	internal List<FontAsset> m_FallbackFontAssetTable; //Field offset: 0x188
	[SerializeField]
	private FontWeightPair[] m_FontWeightTable; //Field offset: 0x190
	[FormerlySerializedAs("normalStyle")]
	[SerializeField]
	internal float m_RegularStyleWeight; //Field offset: 0x198
	[FormerlySerializedAs("normalSpacingOffset")]
	[SerializeField]
	internal float m_RegularStyleSpacing; //Field offset: 0x19C
	[FormerlySerializedAs("boldStyle")]
	[SerializeField]
	internal float m_BoldStyleWeight; //Field offset: 0x1A0
	[FormerlySerializedAs("boldSpacing")]
	[SerializeField]
	internal float m_BoldStyleSpacing; //Field offset: 0x1A4
	[FormerlySerializedAs("italicStyle")]
	[SerializeField]
	internal byte m_ItalicStyleSlant; //Field offset: 0x1A8
	[FormerlySerializedAs("tabSize")]
	[SerializeField]
	internal byte m_TabMultiple; //Field offset: 0x1A9
	internal bool IsFontAssetLookupTablesDirty; //Field offset: 0x1AA
	private nint m_NativeFontAsset; //Field offset: 0x1B0
	private List<Glyph> m_GlyphsToRender; //Field offset: 0x1B8
	private List<Glyph> m_GlyphsRendered; //Field offset: 0x1C0
	private List<uint> m_GlyphIndexList; //Field offset: 0x1C8
	private List<uint> m_GlyphIndexListNewlyAdded; //Field offset: 0x1D0
	internal List<uint> m_GlyphsToAdd; //Field offset: 0x1D8
	internal HashSet<uint> m_GlyphsToAddLookup; //Field offset: 0x1E0
	internal List<Character> m_CharactersToAdd; //Field offset: 0x1E8
	internal HashSet<uint> m_CharactersToAddLookup; //Field offset: 0x1F0
	internal List<uint> s_MissingCharacterList; //Field offset: 0x1F8
	internal HashSet<uint> m_MissingUnicodesFromFontFile; //Field offset: 0x200
	internal Dictionary<ValueTuple<uint, uint>, uint> m_VariantGlyphIndexes; //Field offset: 0x208
	internal bool m_IsClone; //Field offset: 0x210
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal Dictionary<uint, Character> m_CharacterLookupDictionary; //Field offset: 0x218

	public int atlasHeight
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int atlasPadding
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public AtlasPopulationMode atlasPopulationMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public GlyphRenderMode atlasRenderMode
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public Texture2D atlasTexture
	{
		 get { } //Length: 148
	}

	public int atlasTextureCount
	{
		 get { } //Length: 12
	}

	public Texture2D[] atlasTextures
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public int atlasWidth
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public float boldStyleSpacing
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float boldStyleWeight
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[Obsolete("characterLookupTable is deprecated and will be removed in a future release. Advanced Text Generator (ATG) text backend no longer requires character data.", False)]
	public Dictionary<uint, Character> characterLookupTable
	{
		 get { } //Length: 36
	}

	[Obsolete("characterTable is deprecated and will be removed in a future release. Advanced Text Generator (ATG) text backend no longer requires character data.", False)]
	public List<Character> characterTable
	{
		 get { } //Length: 8
		internal set { } //Length: 16
	}

	internal bool clearDynamicDataOnBuild
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FaceInfo faceInfo
	{
		 get { } //Length: 16
		 set { } //Length: 60
	}

	public List<FontAsset> fallbackFontAssetTable
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	internal int familyNameHashCode
	{
		 get { } //Length: 40
		 set { } //Length: 8
	}

	public FontAssetCreationEditorSettings fontAssetCreationEditorSettings
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	[Obsolete("Font feature tables and OTL feature tags are obsolete. OpenType layout is now handled natively by Advanced Text Generator (ATG).", False)]
	public FontFeatureTable fontFeatureTable
	{
		 get { } //Length: 8
		internal set { } //Length: 16
	}

	public FontWeightPair[] fontWeightTable
	{
		 get { } //Length: 8
		internal set { } //Length: 16
	}

	internal List<GlyphRect> freeGlyphRects
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public bool getFontFeatures
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[Obsolete("glyphLookupTable is deprecated and will be removed in a future release.", False)]
	public Dictionary<uint, Glyph> glyphLookupTable
	{
		 get { } //Length: 36
	}

	[Obsolete("glyphTable is deprecated and will be removed in a future release.", False)]
	public List<Glyph> glyphTable
	{
		 get { } //Length: 8
		internal set { } //Length: 16
	}

	public bool isMultiAtlasTexturesEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public byte italicStyleSlant
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal nint nativeFontAsset
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
		 get { } //Length: 24
	}

	public float regularStyleSpacing
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float regularStyleWeight
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Font sourceFontFile
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal int styleNameHashCode
	{
		 get { } //Length: 40
		 set { } //Length: 8
	}

	public byte tabMultiple
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal List<GlyphRect> usedGlyphRects
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	private static FontAsset() { }

	public FontAsset() { }

	[CompilerGenerated]
	private bool <TryAddGlyphs>b__232_0(uint glyphId) { }

	internal void AddCharacterToLookupCache(uint unicode, Character character) { }

	internal void AddCharacterToLookupCache(uint unicode, Character character, FontStyles fontStyle, TextFontWeight fontWeight) { }

	private void AddLigatureSubstitutionRecords(LigatureSubstitutionRecord[] records) { }

	private void AddMarkToBaseAdjustmentRecords(MarkToBaseAdjustmentRecord[] records) { }

	private void AddMarkToMarkAdjustmentRecords(MarkToMarkAdjustmentRecord[] records) { }

	private void AddPairAdjustmentRecords(GlyphPairAdjustmentRecord[] records) { }

	private void AddSynthesizedCharacter(uint unicode, bool isFontFaceLoaded, bool addImmediately = null) { }

	internal void AddSynthesizedCharactersAndFaceMetrics() { }

	internal void ClearAtlasTextures(bool setAtlasSizeToZero = null) { }

	private void ClearCharacterAndGlyphTables() { }

	internal void ClearCharacterAndGlyphTablesInternal() { }

	internal void ClearFallbackCharacterTable() { }

	public void ClearFontAssetData(bool setAtlasSizeToZero = null) { }

	private void ClearFontFeaturesTables() { }

	internal bool ContainsCharacterInLookupCache(uint unicode, FontStyles fontStyle, TextFontWeight fontWeight) { }

	private static nint Create(FaceInfo faceInfo, Font sourceFontFile, Font sourceFont_EditorRef, string sourceFontFilePath, EntityId fontEntityId, nint[] fallbacks, nint[] weightFallbacks, nint[] italicFallbacks, GlyphRenderMode renderMode, byte italicSlant, float boldWeight, int boldSpacing, nint managedObject) { }

	private static nint Create_Injected(in FaceInfo faceInfo, nint sourceFontFile, nint sourceFont_EditorRef, ref ManagedSpanWrapper sourceFontFilePath, in EntityId fontEntityId, ref ManagedSpanWrapper fallbacks, ref ManagedSpanWrapper weightFallbacks, ref ManagedSpanWrapper italicFallbacks, GlyphRenderMode renderMode, byte italicSlant, float boldWeight, int boldSpacing, nint managedObject) { }

	private Character CreateCharacterAndAddToCache(uint unicode, Glyph glyph, FontStyles fontStyle, TextFontWeight fontWeight) { }

	private uint CreateCompositeKey(uint unicode, FontStyles fontStyle = null, TextFontWeight fontWeight = null) { }

	public static FontAsset CreateFontAsset(string familyName, string styleName, int pointSize = null) { }

	[NullableContext(1)]
	public static FontAsset CreateFontAsset(string familyName, string styleName, int pointSize, int padding, GlyphRenderMode renderMode) { }

	private static FontAsset CreateFontAsset(string fontFilePath, int faceIndex, int samplingPointSize, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight, AtlasPopulationMode atlasPopulationMode, bool enableMultiAtlasSupport = null) { }

	public static FontAsset CreateFontAsset(string fontFilePath, int faceIndex, int samplingPointSize, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight) { }

	public static FontAsset CreateFontAsset(Font font, int samplingPointSize, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight, AtlasPopulationMode atlasPopulationMode = null, bool enableMultiAtlasSupport = null) { }

	private static FontAsset CreateFontAsset(Font font, int faceIndex, int samplingPointSize, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight, AtlasPopulationMode atlasPopulationMode = null, bool enableMultiAtlasSupport = null) { }

	public static FontAsset CreateFontAsset(Font font) { }

	private static FontAsset CreateFontAssetFromFamilyName(string familyName, int pointSize = null) { }

	private static FontAsset CreateFontAssetInstance(Font font, int atlasPadding, GlyphRenderMode renderMode, int atlasWidth, int atlasHeight, AtlasPopulationMode atlasPopulationMode, bool enableMultiAtlasSupport) { }

	[NullableContext(1)]
	internal static FontAsset CreateFontAssetInternal(string familyName, string styleName, int pointSize = null) { }

	internal static List<FontAsset> CreateFontAssetOSFallbackList(string[] fallbacksFamilyNames, int pointSize = null) { }

	internal static FontAsset CreateFontAssetWithOSFallbackList(string[] fallbacksFamilyNames, int pointSize = null) { }

	[FreeFunction("FontAsset::CreateHbFaceIfNeeded")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
	internal static void CreateHbFaceIfNeeded() { }

	[FreeFunction("FontAsset::Destroy")]
	private static void Destroy(nint ptr, nint managedObject) { }

	private void DestroyAtlasTextures() { }

	private static void EnsureAdditionalCapacity(List<T> container, int additionalCapacity) { }

	private static void EnsureAdditionalCapacity(Dictionary<TKey, TValue> container, int additionalCapacity) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void EnsureNativeFontAssetIsCreated() { }

	public int get_atlasHeight() { }

	public int get_atlasPadding() { }

	public AtlasPopulationMode get_atlasPopulationMode() { }

	public GlyphRenderMode get_atlasRenderMode() { }

	public Texture2D get_atlasTexture() { }

	public int get_atlasTextureCount() { }

	public Texture2D[] get_atlasTextures() { }

	public int get_atlasWidth() { }

	public float get_boldStyleSpacing() { }

	public float get_boldStyleWeight() { }

	public Dictionary<uint, Character> get_characterLookupTable() { }

	public List<Character> get_characterTable() { }

	internal bool get_clearDynamicDataOnBuild() { }

	public FaceInfo get_faceInfo() { }

	public List<FontAsset> get_fallbackFontAssetTable() { }

	internal int get_familyNameHashCode() { }

	public FontAssetCreationEditorSettings get_fontAssetCreationEditorSettings() { }

	public FontFeatureTable get_fontFeatureTable() { }

	public FontWeightPair[] get_fontWeightTable() { }

	internal List<GlyphRect> get_freeGlyphRects() { }

	public bool get_getFontFeatures() { }

	public Dictionary<uint, Glyph> get_glyphLookupTable() { }

	public List<Glyph> get_glyphTable() { }

	public bool get_isMultiAtlasTexturesEnabled() { }

	public byte get_italicStyleSlant() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
	internal nint get_nativeFontAsset() { }

	public float get_regularStyleSpacing() { }

	public float get_regularStyleWeight() { }

	public Font get_sourceFontFile() { }

	internal int get_styleNameHashCode() { }

	public byte get_tabMultiple() { }

	internal List<GlyphRect> get_usedGlyphRects() { }

	internal bool GetCharacterInLookupCache(uint unicode, FontStyles fontStyle, TextFontWeight fontWeight, out Character character) { }

	public static string GetCharacters(FontAsset fontAsset) { }

	public static int[] GetCharactersArray(FontAsset fontAsset) { }

	internal nint[] GetFallbacks() { }

	internal Glyph GetGlyphInCache(uint glyphID) { }

	internal uint GetGlyphIndex(uint unicode, out bool success) { }

	internal uint GetGlyphIndex(uint unicode) { }

	internal uint GetGlyphVariantIndex(uint unicode, uint variantSelectorUnicode) { }

	private ValueTuple<nint[], nint[]> GetWeightFallbacks() { }

	public bool HasCharacter(uint character, bool searchFallbacks = null, bool tryAddCharacter = null) { }

	public bool HasCharacter(char character, bool searchFallbacks = null, bool tryAddCharacter = null) { }

	public bool HasCharacter(int character) { }

	private bool HasCharacter_Internal(uint character, FontStyles fontStyle = null, TextFontWeight fontWeight = null, bool searchFallbacks = null, bool tryAddCharacter = null) { }

	public bool HasCharacters(string text) { }

	public bool HasCharacters(string text, out uint[] missingCharacters, bool searchFallbacks = null, bool tryAddCharacter = null) { }

	public bool HasCharacters(string text, out List<char> missingCharacters) { }

	private bool HasCharacterWithStyle_Internal(uint character, FontStyles fontStyle, TextFontWeight fontWeight, bool searchFallbacks = null, bool tryAddCharacter = null) { }

	private bool HasRecursion(FontAsset fontAsset) { }

	private bool HasRecursionInternal(FontAsset fontAsset) { }

	internal void ImportFontFeatures() { }

	internal void InitializeCharacterLookupDictionary() { }

	internal void InitializeDictionaryLookupTables() { }

	internal void InitializeGlyphLookupDictionary() { }

	internal void InitializeGlyphPairAdjustmentRecordsLookupDictionary() { }

	internal void InitializeLigatureSubstitutionLookupDictionary() { }

	private static void InitializeList(ICollection source, ref List<T> list, int defaultCapacity = null) { }

	private static void InitializeLookup(ICollection source, ref Dictionary<uint, T> lookup, int defaultCapacity = null) { }

	internal void InitializeMarkToBaseAdjustmentRecordsLookupDictionary() { }

	internal void InitializeMarkToMarkAdjustmentRecordsLookupDictionary() { }

	public bool IsBitmap() { }

	internal bool IsColor() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal bool IsRaster() { }

	internal FontEngineError LoadFontFace() { }

	internal override void OnDestroy() { }

	public void ReadFontAssetDefinition() { }

	internal static void RegisterAtlasTextureForApply(Texture2D texture) { }

	private void RegisterCallbackInstance(FontAsset instance) { }

	internal static void RegisterFontAssetForFontFeatureUpdate(FontAsset fontAsset) { }

	internal static void RegisterFontAssetForKerningUpdate(FontAsset fontAsset) { }

	internal void RemoveCharacterInLookupCache(uint unicode, FontStyles fontStyle, TextFontWeight fontWeight) { }

	internal void set_atlasHeight(int value) { }

	internal void set_atlasPadding(int value) { }

	public void set_atlasPopulationMode(AtlasPopulationMode value) { }

	internal void set_atlasRenderMode(GlyphRenderMode value) { }

	public void set_atlasTextures(Texture2D[] value) { }

	internal void set_atlasWidth(int value) { }

	public void set_boldStyleSpacing(float value) { }

	public void set_boldStyleWeight(float value) { }

	internal void set_characterTable(List<Character> value) { }

	internal void set_clearDynamicDataOnBuild(bool value) { }

	public void set_faceInfo(FaceInfo value) { }

	public void set_fallbackFontAssetTable(List<FontAsset> value) { }

	internal void set_familyNameHashCode(int value) { }

	public void set_fontAssetCreationEditorSettings(FontAssetCreationEditorSettings value) { }

	internal void set_fontFeatureTable(FontFeatureTable value) { }

	internal void set_fontWeightTable(FontWeightPair[] value) { }

	internal void set_freeGlyphRects(List<GlyphRect> value) { }

	public void set_getFontFeatures(bool value) { }

	internal void set_glyphTable(List<Glyph> value) { }

	public void set_isMultiAtlasTexturesEnabled(bool value) { }

	public void set_italicStyleSlant(byte value) { }

	public void set_regularStyleSpacing(float value) { }

	public void set_regularStyleWeight(float value) { }

	internal void set_sourceFontFile(Font value) { }

	internal void set_styleNameHashCode(int value) { }

	public void set_tabMultiple(byte value) { }

	internal void set_usedGlyphRects(List<GlyphRect> value) { }

	private void SetupNewAtlasTexture() { }

	internal void SortAllTables() { }

	internal void SortCharacterTable() { }

	internal void SortFontFeatureTable() { }

	internal void SortGlyphTable() { }

	internal bool TryAddCharacterInternal(uint unicode, FontStyles fontStyle, TextFontWeight fontWeight, out Character character, bool populateLigatures = null) { }

	internal bool TryAddCharacterInternal(uint unicode, out Character character) { }

	public bool TryAddCharacters(uint[] unicodes, out uint[] missingUnicodes, bool includeFontFeatures = null) { }

	public bool TryAddCharacters(string characters, bool includeFontFeatures = null) { }

	public bool TryAddCharacters(uint[] unicodes, bool includeFontFeatures = null) { }

	public bool TryAddCharacters(string characters, out string missingCharacters, bool includeFontFeatures = null) { }

	internal bool TryAddGlyphInternal(uint glyphIndex, out Glyph glyph, bool populateLigatures = null) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
	internal bool TryAddGlyphs(List<uint> glyphsToAdd) { }

	private bool TryAddGlyphsToNewAtlasTexture() { }

	private bool TryAddGlyphToAtlas(uint glyphIndex, out Glyph glyph, bool populateLigatures = null) { }

	private bool TryAddGlyphToTexture(uint glyphIndex, out Glyph glyph, bool populateLigatures = null) { }

	internal bool TryAddGlyphVariantIndexInternal(uint unicode, uint nextCharacter, uint variantGlyphIndex) { }

	internal bool TryGetGlyphVariantIndexInternal(uint unicode, uint nextCharacter, out uint variantGlyphIndex) { }

	internal static void UpdateAtlasTexturesInQueue() { }

	internal void UpdateBoldSpacing() { }

	private static void UpdateBoldSpacing(nint ptr, int boldSpacing) { }

	private static void UpdateBoldWeight(nint ptr, float boldWeight) { }

	internal void UpdateBoldWeight() { }

	internal void UpdateDiacriticalMarkAdjustmentRecords() { }

	internal void UpdateFaceInfo() { }

	private static void UpdateFaceInfo(nint ptr, FaceInfo faceInfo) { }

	private static void UpdateFaceInfo_Injected(nint ptr, in FaceInfo faceInfo) { }

	internal void UpdateFallbacks() { }

	private static void UpdateFallbacks(nint ptr, nint[] fallbacks) { }

	private static void UpdateFallbacks_Injected(nint ptr, ref ManagedSpanWrapper fallbacks) { }

	internal void UpdateFontAssetData() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal static void UpdateFontAssetsInUpdateQueue() { }

	internal static void UpdateFontFeaturesForFontAssetsInQueue() { }

	private void UpdateFontFeaturesForNewlyAddedGlyphs() { }

	internal void UpdateGlyphAdjustmentRecords() { }

	private void UpdateGlyphAdjustmentRecordsForNewGlyphs() { }

	private void UpdateGPOSFontFeaturesForNewlyAddedGlyphs() { }

	private void UpdateGSUBFontFeaturesForNewGlyphIndex(uint glyphIndex) { }

	private static void UpdateItalicAngle(nint ptr, byte italicAngle) { }

	internal void UpdateItalicAngle() { }

	internal void UpdateLigatureSubstitutionRecords() { }

	private static void UpdateRenderMode(nint ptr, GlyphRenderMode renderMode) { }

	internal void UpdateRenderMode() { }

	private static void UpdateWeightFallbacks(nint ptr, nint[] regularFallbacks, nint[] italicFallbacks) { }

	internal void UpdateWeightFallbacks() { }

	private static void UpdateWeightFallbacks_Injected(nint ptr, ref ManagedSpanWrapper regularFallbacks, ref ManagedSpanWrapper italicFallbacks) { }

}

