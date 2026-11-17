namespace UnityEngine;

internal class IMGUITextHandle : TextHandle
{
	internal static NativeTextGenerationSettings nativeSettingsIMGUI; //Field offset: 0x0
	private static List<ValueTuple<int, TagType, string>> m_TempLinks; //Field offset: 0x70
	private static List<List<List<int>>> s_TextElementIndicesByMesh; //Field offset: 0x78
	private static Dictionary<EntityId, HashSet<uint>> s_MissingGlyphsPerFontAsset; //Field offset: 0x80
	private static List<bool> s_HasMultipleColors; //Field offset: 0x88
	private static Dictionary<int, IMGUITextHandle> textHandles; //Field offset: 0x90
	private static LinkedList<TextHandleTuple> textHandlesTuple; //Field offset: 0x98
	private static float lastCleanupTime; //Field offset: 0xA0
	private static int newHandlesSinceCleanup; //Field offset: 0xA4
	internal int hashCode; //Field offset: 0xD4
	internal NativeTextInfo nativeTextInfo; //Field offset: 0xD8
	internal LinkedListNode<TextHandleTuple> tuple; //Field offset: 0xF0
	internal bool isCachedOnNative; //Field offset: 0xF8

	private static IMGUITextHandle() { }

	public IMGUITextHandle() { }

	public override void AddToPermanentCacheAndGenerateMesh() { }

	private static void ClearUnusedTextHandles() { }

	internal void ComputeMeshInfos(ref MeshInfoBindings[] meshInfos) { }

	private static void ConvertGUIStyleToGenerationSettings(TextGenerationSettings settings, GUIStyle style, Color textColor, string text, Rect rect) { }

	internal static void ConvertGUIStyleToNativeTextGenerationSettings(ref NativeTextGenerationSettings nativeSettings, GUIStyle style, Color textColor, string text, Rect rect) { }

	internal static void EmptyManagedCache() { }

	internal static IMGUITextHandle GetATGTextHandle(GUIStyle style, Rect position, string content, Color32 textColor, ref bool isCached) { }

	private static IMGUITextHandle GetATGTextHandle(NativeTextGenerationSettings nativeSettings, bool isCalledFromNative, ref bool isCached, bool update) { }

	internal static IMGUITextHandle GetATGTextHandle(GUIStyle style, Rect position, string content, Color32 textColor, bool update) { }

	internal override TextAsset GetICUAsset() { }

	internal static float GetLineHeight(GUIStyle style) { }

	internal static void GetMeshInfo(GUIStyle style, Color color, string content, Rect rect, ref MeshInfoBindings[] meshInfos, ref Vector2 dimensions, ref int generationId) { }

	private static void GetMeshInfoNative(GUIStyle style, Color color, string content, Rect rect, ref MeshInfoBindings[] meshInfos, ref Vector2 dimensions, ref int generationId) { }

	internal static float GetNativeLineHeightDefault(GUIStyle style) { }

	protected override float GetPixelsPerPoint() { }

	private static IMGUITextHandle GetTextHandle(TextGenerationSettings settings, bool isCalledFromNative, ref bool isCached) { }

	internal static IMGUITextHandle GetTextHandle(GUIStyle style, Rect position, string content, Color32 textColor, bool update = null) { }

	internal static IMGUITextHandle GetTextHandle(GUIStyle style, Rect position, string content, Color32 textColor, ref bool isCached) { }

	internal static ValueTuple<TextSettings, FontAsset, int> GetTextSettingsFontAssetAndFontSize(GUIStyle style) { }

	internal static bool IsAdvancedTextEnabled() { }

	internal override bool IsAdvancedTextEnabledForElement() { }

	private static TextOverflow LegacyClippingToNativeOverflow(TextClipping clipping) { }

	private static TextOverflowMode LegacyClippingToNewOverflow(TextClipping clipping) { }

	private static void ParseRichText(ref NativeTextGenerationSettings nativeSettings) { }

	private static void PopulateGlyphs(Dictionary<EntityId, HashSet<uint>> missingGlyphsPerFontAsset) { }

	private static bool ShouldCleanup(float currentTime, float lastTime, float cleanupThreshold) { }

	public void UpdateNative(ref bool isCached) { }

}

