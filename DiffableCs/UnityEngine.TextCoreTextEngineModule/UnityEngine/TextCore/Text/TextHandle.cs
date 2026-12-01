namespace UnityEngine.TextCore.Text;

internal class TextHandle
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(TextLib textLib) { }

	}

	private protected enum TextHandleFlags : int
	{
		IsCachedPermanentTextCore = null,
		IsCachedPermanentATG = null,
	}

	internal static TextHandleTemporaryCache s_TemporaryCache; //Field offset: 0x0
	internal static TextHandlePermanentCache s_PermanentCache; //Field offset: 0x8
	private static TextGenerationSettings[] s_Settings; //Field offset: 0x10
	private static TextGenerator[] s_Generators; //Field offset: 0x18
	private static TextInfo[] s_TextInfosCommon; //Field offset: 0x20
	private static TextLib s_TextLib; //Field offset: 0x28
	internal NativeTextGenerationSettings nativeSettings; //Field offset: 0x10
	protected Vector2 pixelPreferedSize; //Field offset: 0x80
	private Rect m_ScreenRect; //Field offset: 0x88
	private float m_LineHeightDefault; //Field offset: 0x98
	private bool m_IsPlaceholder; //Field offset: 0x9C
	protected bool m_IsElided; //Field offset: 0x9D
	private int m_CreateGenerationIteration; //Field offset: 0xA0
	private nint m_TextGenerationInfo; //Field offset: 0xA8
	private LinkedListNode<TextCacheEntry> <TextInfoNode>k__BackingField; //Field offset: 0xB0
	private bool <IsCachedTemporary>k__BackingField; //Field offset: 0xB8
	private protected TextHandleFlags m_TextHandleFlags; //Field offset: 0xBC
	internal int m_PreviousGenerationSettingsHash; //Field offset: 0xC0
	protected bool isDirty; //Field offset: 0xC4
	internal List<ValueTuple<int, TagType, string>> m_Links; //Field offset: 0xC8
	internal int m_HoveredTag; //Field offset: 0xD0

	internal int characterCount
	{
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

	protected internal bool IsCachedPermanent
	{
		 get { } //Length: 16
	}

	internal bool IsCachedPermanentATG
	{
		 get { } //Length: 136
		 set { } //Length: 28
	}

	internal bool IsCachedPermanentTextCore
	{
		 get { } //Length: 432
		 set { } //Length: 28
	}

	internal bool IsCachedTemporary
	{
		 get { } //Length: 8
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
		 get { } //Length: 48
	}

	internal static TextGenerationSettings settings
	{
		 get { } //Length: 124
	}

	internal static TextGenerationSettings[] settingsArray
	{
		 get { } //Length: 368
	}

	internal nint textGenerationInfo
	{
		 get { } //Length: 220
		 set { } //Length: 212
	}

	internal TextInfo textInfo
	{
		 get { } //Length: 204
	}

	internal static TextInfo textInfoCommon
	{
		 get { } //Length: 124
	}

	internal LinkedListNode<TextCacheEntry> TextInfoNode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal static TextInfo[] textInfosCommon
	{
		 get { } //Length: 368
	}

	protected internal TextLib textLib
	{
		 get { } //Length: 100
	}

	internal bool useAdvancedText
	{
		 get { } //Length: 12
	}

	private static TextHandle() { }

	public TextHandle() { }

	public void AddTextInfoToTemporaryCache(int hashCode) { }

	public virtual void AddToPermanentCacheAndGenerateMesh() { }

	internal ValueTuple<int, TagType, string> ATGFindIntersectingLink(Vector2 point) { }

	public void CacheTextGenerationInfo() { }

	internal static float ConvertPixelUnitsToTextCoreRelativeUnits(float fontSize, FontAsset fontAsset) { }

	protected override void Finalize() { }

	public int FindIntersectingLink(Vector3 position, bool inverseYAxis = null) { }

	internal int get_characterCount() { }

	private static TextGenerator get_generator() { }

	internal static TextGenerator[] get_generators() { }

	protected internal bool get_IsCachedPermanent() { }

	internal bool get_IsCachedPermanentATG() { }

	internal bool get_IsCachedPermanentTextCore() { }

	internal bool get_IsCachedTemporary() { }

	public virtual bool get_IsPlaceholder() { }

	protected internal List<ValueTuple<int, TagType, string>> get_Links() { }

	internal Vector2 get_preferredSize() { }

	internal static TextGenerationSettings get_settings() { }

	internal static TextGenerationSettings[] get_settingsArray() { }

	internal nint get_textGenerationInfo() { }

	internal TextInfo get_textInfo() { }

	internal static TextInfo get_textInfoCommon() { }

	internal LinkedListNode<TextCacheEntry> get_TextInfoNode() { }

	internal static TextInfo[] get_textInfosCommon() { }

	protected internal TextLib get_textLib() { }

	internal bool get_useAdvancedText() { }

	public float GetCharacterHeightFromIndex(int index) { }

	public int GetCorrespondingStringIndex(int index) { }

	public int GetCursorIndexFromPosition(Vector2 position, bool inverseYAxis = null) { }

	public virtual Vector2 GetCursorPositionFromStringIndexUsingCharacterHeight(int index, bool inverseYAxis = null) { }

	public Vector2 GetCursorPositionFromStringIndexUsingLineHeight(int index, bool useXAdvance = null, bool inverseYAxis = null) { }

	public int GetEndOfPreviousWord(int currentIndex) { }

	public int GetFirstCharacterIndexOnLine(int currentIndex) { }

	internal Rect[] GetHighlightRectangles(int cursorIndex, int selectIndex) { }

	internal virtual TextAsset GetICUAsset() { }

	internal static TextAsset GetICUAssetStaticFalback() { }

	public int GetLastCharacterIndexOnLine(int currentIndex) { }

	public float GetLineHeight(int lineNumber) { }

	internal static float GetLineHeightDefault(FontAsset fontAsset, int fontSize) { }

	public float GetLineHeightFromCharacterIndex(int index) { }

	public LineInfo GetLineInfoFromCharacterIndex(int index) { }

	public int GetLineNumber(int index) { }

	protected virtual float GetPixelsPerPoint() { }

	public int GetStartOfNextWord(int currentIndex) { }

	public int IndexOf(char value, int startIndex) { }

	private static void InitArray(ref T[] array, Func<T> createInstance) { }

	protected internal void InitTextLib() { }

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

	internal void set_IsCachedTemporary(bool value) { }

	internal void set_textGenerationInfo(nint value) { }

	internal void set_TextInfoNode(LinkedListNode<TextCacheEntry> value) { }

	public virtual void SetDirty() { }

	public string Substring(int startIndex, int length) { }

	internal TextInfo Update() { }

	public static void UpdateCurrentFrame() { }

	internal void UpdatePreferredSize() { }

	protected void UpdatePreferredValues(TextGenerationSettings tgs) { }

	internal TextInfo UpdateWithHash(int hashCode) { }

}

