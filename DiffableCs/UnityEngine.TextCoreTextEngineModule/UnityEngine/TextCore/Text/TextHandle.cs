namespace UnityEngine.TextCore.Text;

[DebuggerDisplay("{settings.text}")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule", "UnityEditor.QuickSearchModule"})]
internal class TextHandle
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(TextLib textLib) { }

	}

	[Flags]
	private protected enum TextHandleFlags : int
	{
		IsCachedPermanentTextCore = null,
		IsCachedPermanentATG = null,
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static TextHandleTemporaryCache s_TemporaryCache; //Field offset: 0x0
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static TextHandlePermanentCache s_PermanentCache; //Field offset: 0x8
	private static TextGenerationSettings[] s_Settings; //Field offset: 0x10
	private static TextGenerator[] s_Generators; //Field offset: 0x18
	private static TextInfo[] s_TextInfosCommon; //Field offset: 0x20
	private static TextLib s_TextLib; //Field offset: 0x28
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal NativeTextGenerationSettings nativeSettings; //Field offset: 0x10
	protected Vector2 pixelPreferedSize; //Field offset: 0x80
	private Rect m_ScreenRect; //Field offset: 0x88
	private float m_LineHeightDefault; //Field offset: 0x98
	private bool m_IsPlaceholder; //Field offset: 0x9C
	protected bool m_IsElided; //Field offset: 0x9D
	private int m_CreateGenerationIteration; //Field offset: 0xA0
	private nint m_TextGenerationInfo; //Field offset: 0xA8
	[CompilerGenerated]
	private LinkedListNode<TextCacheEntry> <TextInfoNode>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private bool <IsCachedTemporary>k__BackingField; //Field offset: 0xB8
	private protected TextHandleFlags m_TextHandleFlags; //Field offset: 0xBC
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal int m_PreviousGenerationSettingsHash; //Field offset: 0xC0
	protected bool isDirty; //Field offset: 0xC4
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal List<ValueTuple<int, TagType, string>> m_Links; //Field offset: 0xC8
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal int m_HoveredTag; //Field offset: 0xD0

	internal int characterCount
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		 get { } //Length: 120
	}

	private static TextGenerator generator
	{
		 get { } //Length: 124
	}

	internal static TextGenerator[] generators
	{
		 get { } //Length: 368
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	protected internal bool IsCachedPermanent
	{
		 get { } //Length: 16
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal bool IsCachedPermanentATG
	{
		 get { } //Length: 136
		 set { } //Length: 28
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool IsCachedPermanentTextCore
	{
		 get { } //Length: 432
		 set { } //Length: 28
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool IsCachedTemporary
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public virtual bool IsPlaceholder
	{
		 get { } //Length: 8
	}

	protected internal List<ValueTuple<int, TagType, string>> Links
	{
		 get { } //Length: 132
	}

	internal Vector2 preferredSize
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		 get { } //Length: 48
	}

	internal static TextGenerationSettings settings
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		 get { } //Length: 124
	}

	internal static TextGenerationSettings[] settingsArray
	{
		 get { } //Length: 368
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal nint textGenerationInfo
	{
		 get { } //Length: 220
		 set { } //Length: 212
	}

	internal TextInfo textInfo
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		 get { } //Length: 204
	}

	internal static TextInfo textInfoCommon
	{
		 get { } //Length: 124
	}

	internal LinkedListNode<TextCacheEntry> TextInfoNode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal static TextInfo[] textInfosCommon
	{
		 get { } //Length: 368
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	protected internal TextLib textLib
	{
		 get { } //Length: 100
	}

	internal bool useAdvancedText
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
		 get { } //Length: 12
	}

	private static TextHandle() { }

	public TextHandle() { }

	public void AddTextInfoToTemporaryCache(int hashCode) { }

	public virtual void AddToPermanentCacheAndGenerateMesh() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal ValueTuple<int, TagType, string> ATGFindIntersectingLink(Vector2 point) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	public void CacheTextGenerationInfo() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static float ConvertPixelUnitsToTextCoreRelativeUnits(float fontSize, FontAsset fontAsset) { }

	protected override void Finalize() { }

	public int FindIntersectingLink(Vector3 position, bool inverseYAxis = null) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal int get_characterCount() { }

	private static TextGenerator get_generator() { }

	internal static TextGenerator[] get_generators() { }

	protected internal bool get_IsCachedPermanent() { }

	internal bool get_IsCachedPermanentATG() { }

	internal bool get_IsCachedPermanentTextCore() { }

	[CompilerGenerated]
	internal bool get_IsCachedTemporary() { }

	public virtual bool get_IsPlaceholder() { }

	protected internal List<ValueTuple<int, TagType, string>> get_Links() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal Vector2 get_preferredSize() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal static TextGenerationSettings get_settings() { }

	internal static TextGenerationSettings[] get_settingsArray() { }

	internal nint get_textGenerationInfo() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal TextInfo get_textInfo() { }

	internal static TextInfo get_textInfoCommon() { }

	[CompilerGenerated]
	internal LinkedListNode<TextCacheEntry> get_TextInfoNode() { }

	internal static TextInfo[] get_textInfosCommon() { }

	protected internal TextLib get_textLib() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal bool get_useAdvancedText() { }

	public float GetCharacterHeightFromIndex(int index) { }

	public int GetCorrespondingStringIndex(int index) { }

	public int GetCursorIndexFromPosition(Vector2 position, bool inverseYAxis = null) { }

	public virtual Vector2 GetCursorPositionFromStringIndexUsingCharacterHeight(int index, bool inverseYAxis = null) { }

	public Vector2 GetCursorPositionFromStringIndexUsingLineHeight(int index, bool useXAdvance = null, bool inverseYAxis = null) { }

	public int GetEndOfPreviousWord(int currentIndex) { }

	public int GetFirstCharacterIndexOnLine(int currentIndex) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal Rect[] GetHighlightRectangles(int cursorIndex, int selectIndex) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal virtual TextAsset GetICUAsset() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal static TextAsset GetICUAssetStaticFalback() { }

	public int GetLastCharacterIndexOnLine(int currentIndex) { }

	public float GetLineHeight(int lineNumber) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal static float GetLineHeightDefault(FontAsset fontAsset, int fontSize) { }

	public float GetLineHeightFromCharacterIndex(int index) { }

	public LineInfo GetLineInfoFromCharacterIndex(int index) { }

	public int GetLineNumber(int index) { }

	protected virtual float GetPixelsPerPoint() { }

	public int GetStartOfNextWord(int currentIndex) { }

	public int IndexOf(char value, int startIndex) { }

	private static void InitArray(ref T[] array, Func<T> createInstance) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	protected internal void InitTextLib() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal static void InitThreadArrays() { }

	internal virtual bool IsAdvancedTextEnabledForElement() { }

	public bool IsDirty(int hashCode) { }

	internal bool IsMainDirectionRTL() { }

	public int LastIndexOf(char value, int startIndex) { }

	public int LineDownCharacterPosition(int originalLogicalPos) { }

	public int LineUpCharacterPosition(int originalLogicalPos) { }

	public int NextCodePointIndex(int currentIndex) { }

	protected Vector2 PixelsToPoints(Vector2 pixel) { }

	protected float PixelsToPoints(float pixel) { }

	protected Vector2 PointsToPixels(Vector2 point) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal bool PrepareFontAsset() { }

	public int PreviousCodePointIndex(int currentIndex) { }

	public void RemoveFromPermanentCache() { }

	public virtual void RemoveFromPermanentCacheATG() { }

	public void RemoveFromPermanentCacheTextCore() { }

	public void RemoveFromTemporaryCache() { }

	public void SelectCurrentParagraph(ref int cursorIndex, ref int selectIndex) { }

	public void SelectCurrentWord(int index, ref int cursorIndex, ref int selectIndex) { }

	public void SelectToEndOfParagraph(ref int cursorIndex) { }

	public void SelectToNextParagraph(ref int cursorIndex) { }

	public void SelectToPreviousParagraph(ref int cursorIndex) { }

	public void SelectToStartOfParagraph(ref int cursorIndex) { }

	internal void set_IsCachedPermanentATG(bool value) { }

	internal void set_IsCachedPermanentTextCore(bool value) { }

	[CompilerGenerated]
	internal void set_IsCachedTemporary(bool value) { }

	internal void set_textGenerationInfo(nint value) { }

	[CompilerGenerated]
	internal void set_TextInfoNode(LinkedListNode<TextCacheEntry> value) { }

	public virtual void SetDirty() { }

	public string Substring(int startIndex, int length) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal TextInfo Update() { }

	public static void UpdateCurrentFrame() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal void UpdatePreferredSize() { }

	protected void UpdatePreferredValues(TextGenerationSettings tgs) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal TextInfo UpdateWithHash(int hashCode) { }

}

