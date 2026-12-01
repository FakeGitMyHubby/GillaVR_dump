namespace UnityEngine.TextCore.Text;

public class TextSettings : ScriptableObject
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SpriteGlyph, uint> <>9__43_0; //Field offset: 0x8
		public static Func<SpriteCharacter, uint> <>9__44_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal uint <SortCharacterTable>b__44_0(SpriteCharacter c) { }

		internal uint <SortGlyphTable>b__43_0(SpriteGlyph item) { }

	}

	internal struct FontReferenceMap
	{
		public Font font; //Field offset: 0x0
		public FontAsset fontAsset; //Field offset: 0x8

		public FontReferenceMap(Font font, FontAsset fontAsset) { }

	}

	private static FontAsset s_RuntimeDefault; //Field offset: 0x0
	private static SpriteAsset <s_GlobalSpriteAsset>k__BackingField; //Field offset: 0x8
	private string m_StyleSheetsResourcePath; //Field offset: 0x18
	protected string m_Version; //Field offset: 0x20
	internal bool m_ShowObsoleteProperties; //Field offset: 0x28
	protected FontAsset m_DefaultFontAsset; //Field offset: 0x30
	protected string m_DefaultFontAssetPath; //Field offset: 0x38
	protected List<FontAsset> m_FallbackFontAssets; //Field offset: 0x40
	protected bool m_MatchMaterialPreset; //Field offset: 0x48
	protected int m_MissingCharacterUnicode; //Field offset: 0x4C
	private List<FontAsset> m_FallbackOSFontAssets; //Field offset: 0x50
	protected bool m_ClearDynamicDataOnBuild; //Field offset: 0x58
	private bool m_EnableEmojiSupport; //Field offset: 0x59
	private List<TextAsset> m_EmojiFallbackTextAssets; //Field offset: 0x60
	protected SpriteAsset m_DefaultSpriteAsset; //Field offset: 0x68
	protected string m_DefaultSpriteAssetPath; //Field offset: 0x70
	protected List<SpriteAsset> m_FallbackSpriteAssets; //Field offset: 0x78
	protected uint m_MissingSpriteCharacterUnicode; //Field offset: 0x80
	protected TextStyleSheet m_DefaultStyleSheet; //Field offset: 0x88
	protected string m_DefaultColorGradientPresetsPath; //Field offset: 0x90
	protected UnicodeLineBreakingRules m_UnicodeLineBreakingRules; //Field offset: 0x98
	protected bool m_DisplayWarnings; //Field offset: 0xA0
	internal Dictionary<int, FontAsset> m_FontLookup; //Field offset: 0xA8
	internal List<FontReferenceMap> m_FontReferences; //Field offset: 0xB0
	private nint m_NativeTextSettings; //Field offset: 0xB8
	private bool m_IsNativeTextSettingsDirty; //Field offset: 0xC0

	public bool clearDynamicDataOnBuild
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string defaultColorGradientPresetsPath
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FontAsset defaultFontAsset
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string defaultFontAssetPath
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SpriteAsset defaultSpriteAsset
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string defaultSpriteAssetPath
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TextStyleSheet defaultStyleSheet
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool displayWarnings
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public List<TextAsset> emojiFallbackTextAssets
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public bool enableEmojiSupport
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public List<FontAsset> fallbackFontAssets
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	internal List<FontAsset> fallbackOSFontAssets
	{
		 get { } //Length: 48
	}

	public List<SpriteAsset> fallbackSpriteAssets
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool isFallbackOSFontAssetsInitialized
	{
		 get { } //Length: 16
	}

	public UnicodeLineBreakingRules lineBreakingRules
	{
		 get { } //Length: 132
		 set { } //Length: 8
	}

	public bool matchMaterialPreset
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int missingCharacterUnicode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public uint missingSpriteCharacterUnicode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal nint nativeTextSettings
	{
		 get { } //Length: 24
	}

	internal static SpriteAsset s_GlobalSpriteAsset
	{
		 get { } //Length: 72
		private set { } //Length: 80
	}

	public string styleSheetsResourcePath
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string version
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public TextSettings() { }

	private static nint CreateNativeObject(nint[] fallbacks, nint managedObject) { }

	private static nint CreateNativeObject_Injected(ref ManagedSpanWrapper fallbacks, nint managedObject) { }

	private static void DestroyNativeObject(nint m_NativeTextSettings, nint managedObject) { }

	public bool get_clearDynamicDataOnBuild() { }

	public string get_defaultColorGradientPresetsPath() { }

	public FontAsset get_defaultFontAsset() { }

	public string get_defaultFontAssetPath() { }

	public SpriteAsset get_defaultSpriteAsset() { }

	public string get_defaultSpriteAssetPath() { }

	public TextStyleSheet get_defaultStyleSheet() { }

	public bool get_displayWarnings() { }

	public List<TextAsset> get_emojiFallbackTextAssets() { }

	public bool get_enableEmojiSupport() { }

	public List<FontAsset> get_fallbackFontAssets() { }

	internal List<FontAsset> get_fallbackOSFontAssets() { }

	public List<SpriteAsset> get_fallbackSpriteAssets() { }

	internal bool get_isFallbackOSFontAssetsInitialized() { }

	public UnicodeLineBreakingRules get_lineBreakingRules() { }

	public bool get_matchMaterialPreset() { }

	public int get_missingCharacterUnicode() { }

	public uint get_missingSpriteCharacterUnicode() { }

	internal nint get_nativeTextSettings() { }

	internal static SpriteAsset get_s_GlobalSpriteAsset() { }

	public string get_styleSheetsResourcePath() { }

	public string get_version() { }

	internal FontAsset GetCachedFontAsset(Font font) { }

	private FontAsset GetDefaultFont() { }

	internal virtual List<FontAsset> GetFallbackFontAssets(bool isRaster, int textPixelSize = null) { }

	internal FontAsset GetFontAsset() { }

	private nint[] GetGlobalFallbacks() { }

	private List<FontAsset> GetOSFontAssetList() { }

	protected void InitializeFontReferenceLookup() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	public void set_clearDynamicDataOnBuild(bool value) { }

	public void set_defaultColorGradientPresetsPath(string value) { }

	public void set_defaultFontAsset(FontAsset value) { }

	public void set_defaultFontAssetPath(string value) { }

	public void set_defaultSpriteAsset(SpriteAsset value) { }

	public void set_defaultSpriteAssetPath(string value) { }

	public void set_defaultStyleSheet(TextStyleSheet value) { }

	public void set_displayWarnings(bool value) { }

	public void set_emojiFallbackTextAssets(List<TextAsset> value) { }

	public void set_enableEmojiSupport(bool value) { }

	public void set_fallbackFontAssets(List<FontAsset> value) { }

	public void set_fallbackSpriteAssets(List<SpriteAsset> value) { }

	public void set_lineBreakingRules(UnicodeLineBreakingRules value) { }

	public void set_matchMaterialPreset(bool value) { }

	public void set_missingCharacterUnicode(int value) { }

	public void set_missingSpriteCharacterUnicode(uint value) { }

	private static void set_s_GlobalSpriteAsset(SpriteAsset value) { }

	public void set_styleSheetsResourcePath(string value) { }

	internal void set_version(string value) { }

	internal void SetNativeTextSettingsDirty() { }

	private static void UpdateFallbacks(nint ptr, nint[] fallbacks) { }

	private static void UpdateFallbacks_Injected(nint ptr, ref ManagedSpanWrapper fallbacks) { }

	internal void UpdateNativeTextSettings() { }

}

