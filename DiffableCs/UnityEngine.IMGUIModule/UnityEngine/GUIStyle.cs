namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUIStyle.bindings.h")]
[NativeHeader("IMGUIScriptingClasses.h")]
[RequiredByNativeCode]
public sealed class GUIStyle
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(GUIStyleState guiStyleState) { }

	}

	internal static bool showKeyboardFocus; //Field offset: 0x0
	private static GUIStyle s_None; //Field offset: 0x8
	internal static Nullable<bool> useAdvancedText; //Field offset: 0x10
	internal nint m_Ptr; //Field offset: 0x10
	private GUIStyleState m_Normal; //Field offset: 0x18
	private GUIStyleState m_Hover; //Field offset: 0x20
	private GUIStyleState m_Active; //Field offset: 0x28
	private GUIStyleState m_Focused; //Field offset: 0x30
	private GUIStyleState m_OnNormal; //Field offset: 0x38
	private GUIStyleState m_OnHover; //Field offset: 0x40
	private GUIStyleState m_OnActive; //Field offset: 0x48
	private GUIStyleState m_OnFocused; //Field offset: 0x50
	private RectOffset m_Border; //Field offset: 0x58
	private RectOffset m_Padding; //Field offset: 0x60
	private RectOffset m_Margin; //Field offset: 0x68
	private RectOffset m_Overflow; //Field offset: 0x70
	private string m_Name; //Field offset: 0x78

	public GUIStyleState active
	{
		 get { } //Length: 80
	}

	[NativeProperty("m_Alignment", False, 1)]
	public TextAnchor alignment
	{
		 get { } //Length: 144
		 set { } //Length: 160
	}

	public RectOffset border
	{
		 set { } //Length: 24
	}

	[NativeProperty("m_Clipping", False, 1)]
	public TextClipping clipping
	{
		 get { } //Length: 144
	}

	[NativeProperty("m_ContentOffset", False, 1)]
	public Vector2 contentOffset
	{
		 get { } //Length: 168
		 set { } //Length: 164
	}

	[NativeProperty("m_FixedHeight", False, 1)]
	public float fixedHeight
	{
		 get { } //Length: 144
	}

	[NativeProperty("m_FixedWidth", False, 1)]
	public float fixedWidth
	{
		 get { } //Length: 144
	}

	[NativeProperty("Font", False, 0)]
	public Font font
	{
		 get { } //Length: 172
	}

	[NativeProperty("m_FontSize", False, 1)]
	public int fontSize
	{
		 get { } //Length: 144
		 set { } //Length: 160
	}

	[NativeProperty("m_FontStyle", False, 1)]
	public FontStyle fontStyle
	{
		 get { } //Length: 144
	}

	public GUIStyleState hover
	{
		 get { } //Length: 80
	}

	[NativeProperty("m_ImagePosition", False, 1)]
	public ImagePosition imagePosition
	{
		 get { } //Length: 144
	}

	[NativeProperty("m_ClipOffset", False, 1)]
	internal Vector2 Internal_clipOffset
	{
		 get { } //Length: 168
		 set { } //Length: 164
	}

	public bool isHeightDependantOnWidth
	{
		 get { } //Length: 64
	}

	public float lineHeight
	{
		 get { } //Length: 216
	}

	public RectOffset margin
	{
		 get { } //Length: 152
		 set { } //Length: 24
	}

	public string name
	{
		 get { } //Length: 64
		 set { } //Length: 44
	}

	public static GUIStyle none
	{
		 get { } //Length: 144
	}

	public GUIStyleState normal
	{
		 get { } //Length: 80
	}

	public RectOffset padding
	{
		 get { } //Length: 152
		 set { } //Length: 24
	}

	[NativeProperty("Name", False, 0)]
	internal string rawName
	{
		 get { } //Length: 368
		 set { } //Length: 540
	}

	[NativeProperty("m_RichText", False, 1)]
	public bool richText
	{
		 get { } //Length: 144
	}

	[NativeProperty("m_StretchHeight", False, 1)]
	public bool stretchHeight
	{
		 get { } //Length: 144
		 set { } //Length: 160
	}

	[NativeProperty("m_StretchWidth", False, 1)]
	public bool stretchWidth
	{
		 get { } //Length: 144
	}

	[NativeProperty("m_WordWrap", False, 1)]
	public bool wordWrap
	{
		 get { } //Length: 144
		 set { } //Length: 160
	}

	private static GUIStyle() { }

	public GUIStyle(GUIStyle other) { }

	public GUIStyle() { }

	[FreeFunction(Name = "GUIStyle_Bindings::AssignRectOffset", HasExplicitThis = True)]
	private void AssignRectOffset(int idx, nint srcRectOffset) { }

	private static void AssignRectOffset_Injected(nint _unity_self, int idx, nint srcRectOffset) { }

	public float CalcHeight(GUIContent content, float width) { }

	public void CalcMinMaxWidth(GUIContent content, out float minWidth, out float maxWidth) { }

	public Vector2 CalcSize(GUIContent content) { }

	internal Vector2 CalcSizeWithConstraints(GUIContent content, Vector2 constraints) { }

	public void Draw(Rect position, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	public void Draw(Rect position, GUIContent content, int controlID) { }

	public void Draw(Rect position, GUIContent content, int controlID, bool on, bool hover) { }

	private void Draw(Rect position, GUIContent content, int controlId, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	public void Draw(Rect position, GUIContent content, int controlID, bool on) { }

	public void DrawCursor(Rect position, GUIContent content, int controlID, int character) { }

	public void DrawWithTextSelection(Rect position, GUIContent content, int controlID, int firstSelectedCharacter, int lastSelectedCharacter) { }

	internal void DrawWithTextSelection(Rect position, GUIContent content, bool isActive, bool hasKeyboardFocus, int firstSelectedCharacter, int lastSelectedCharacter, bool drawSelectionAsComposition, Color selectionColor) { }

	internal void DrawWithTextSelection(Rect position, GUIContent content, int controlID, int firstSelectedCharacter, int lastSelectedCharacter, bool drawSelectionAsComposition) { }

	[RequiredByNativeCode]
	internal static void EmptyManagedCache() { }

	protected override void Finalize() { }

	public GUIStyleState get_active() { }

	public TextAnchor get_alignment() { }

	private static TextAnchor get_alignment_Injected(nint _unity_self) { }

	public TextClipping get_clipping() { }

	private static TextClipping get_clipping_Injected(nint _unity_self) { }

	public Vector2 get_contentOffset() { }

	private static void get_contentOffset_Injected(nint _unity_self, out Vector2 ret) { }

	public float get_fixedHeight() { }

	private static float get_fixedHeight_Injected(nint _unity_self) { }

	public float get_fixedWidth() { }

	private static float get_fixedWidth_Injected(nint _unity_self) { }

	public Font get_font() { }

	private static nint get_font_Injected(nint _unity_self) { }

	public int get_fontSize() { }

	private static int get_fontSize_Injected(nint _unity_self) { }

	public FontStyle get_fontStyle() { }

	private static FontStyle get_fontStyle_Injected(nint _unity_self) { }

	public GUIStyleState get_hover() { }

	public ImagePosition get_imagePosition() { }

	private static ImagePosition get_imagePosition_Injected(nint _unity_self) { }

	internal Vector2 get_Internal_clipOffset() { }

	private static void get_Internal_clipOffset_Injected(nint _unity_self, out Vector2 ret) { }

	public bool get_isHeightDependantOnWidth() { }

	public float get_lineHeight() { }

	public RectOffset get_margin() { }

	public string get_name() { }

	public static GUIStyle get_none() { }

	public GUIStyleState get_normal() { }

	public RectOffset get_padding() { }

	internal string get_rawName() { }

	private static void get_rawName_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	public bool get_richText() { }

	private static bool get_richText_Injected(nint _unity_self) { }

	public bool get_stretchHeight() { }

	private static bool get_stretchHeight_Injected(nint _unity_self) { }

	public bool get_stretchWidth() { }

	private static bool get_stretchWidth_Injected(nint _unity_self) { }

	public bool get_wordWrap() { }

	private static bool get_wordWrap_Injected(nint _unity_self) { }

	public Vector2 GetCursorPixelPosition(Rect position, GUIContent content, int cursorStringIndex) { }

	[FreeFunction(Name = "GUIStyle::GetDefaultFont")]
	internal static Font GetDefaultFont() { }

	private static nint GetDefaultFont_Injected() { }

	[RequiredByNativeCode]
	internal static void GetDimensions(GUIStyle style, Color color, string content, Rect rect, ref Vector2 dimensions) { }

	[RequiredByNativeCode]
	internal static void GetLineHeight(GUIStyle style, ref float lineHeight) { }

	[RequiredByNativeCode]
	internal static void GetMeshInfo(GUIStyle style, Color color, string content, Rect rect, ref MeshInfoBindings[] meshInfos, ref Vector2 dimensions, ref int generationId) { }

	internal Vector2 GetPreferredSize(string content, Rect rect) { }

	[FreeFunction(Name = "GUIStyle_Bindings::GetRectOffsetPtr", HasExplicitThis = True)]
	private nint GetRectOffsetPtr(int idx) { }

	private static nint GetRectOffsetPtr_Injected(nint _unity_self, int idx) { }

	[FreeFunction(Name = "GUIStyle_Bindings::GetStyleStatePtr", IsThreadSafe = True, HasExplicitThis = True)]
	private nint GetStyleStatePtr(int idx) { }

	private static nint GetStyleStatePtr_Injected(nint _unity_self, int idx) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_CalcHeight", HasExplicitThis = True)]
	private float Internal_CalcHeight(GUIContent content, float width) { }

	private static float Internal_CalcHeight_Injected(nint _unity_self, GUIContent content, float width) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_CalcMinMaxWidth", HasExplicitThis = True)]
	private Vector2 Internal_CalcMinMaxWidth(GUIContent content) { }

	private static void Internal_CalcMinMaxWidth_Injected(nint _unity_self, GUIContent content, out Vector2 ret) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_CalcSize", HasExplicitThis = True)]
	internal Vector2 Internal_CalcSize(GUIContent content) { }

	private static void Internal_CalcSize_Injected(nint _unity_self, GUIContent content, out Vector2 ret) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_CalcSizeWithConstraints", HasExplicitThis = True)]
	internal Vector2 Internal_CalcSizeWithConstraints(GUIContent content, Vector2 maxSize) { }

	private static void Internal_CalcSizeWithConstraints_Injected(nint _unity_self, GUIContent content, in Vector2 maxSize, out Vector2 ret) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Copy", IsThreadSafe = True)]
	private static nint Internal_Copy(GUIStyle self, GUIStyle other) { }

	private static nint Internal_Copy_Injected(GUIStyle self, nint other) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Create", IsThreadSafe = True)]
	private static nint Internal_Create(GUIStyle self) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Destroy", IsThreadSafe = True)]
	private static void Internal_Destroy(nint self) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_DestroyTextGenerator")]
	internal static void Internal_DestroyTextGenerator(int meshInfoId) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Draw", HasExplicitThis = True)]
	private void Internal_Draw(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	private static void Internal_Draw_Injected(nint _unity_self, in Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_Draw2", HasExplicitThis = True)]
	private void Internal_Draw2(Rect position, GUIContent content, int controlID, bool on) { }

	private static void Internal_Draw2_Injected(nint _unity_self, in Rect position, GUIContent content, int controlID, bool on) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_DrawCursor", HasExplicitThis = True)]
	private void Internal_DrawCursor(Rect position, GUIContent content, Vector2 pos, Color cursorColor) { }

	private static void Internal_DrawCursor_Injected(nint _unity_self, in Rect position, GUIContent content, in Vector2 pos, in Color cursorColor) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_DrawWithTextSelection", HasExplicitThis = True)]
	private void Internal_DrawWithTextSelection(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus, bool drawSelectionAsComposition, Vector2 cursorFirstPosition, Vector2 cursorLastPosition, Color cursorColor, Color selectionColor) { }

	private static void Internal_DrawWithTextSelection_Injected(nint _unity_self, in Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus, bool drawSelectionAsComposition, in Vector2 cursorFirstPosition, in Vector2 cursorLastPosition, in Color cursorColor, in Color selectionColor) { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_GetCursorFlashOffset")]
	private static float Internal_GetCursorFlashOffset() { }

	[FreeFunction(Name = "GUIStyle_Bindings::Internal_GetTextRectOffset", HasExplicitThis = True)]
	internal Vector2 Internal_GetTextRectOffset(Rect screenRect, GUIContent content, Vector2 textSize) { }

	private static void Internal_GetTextRectOffset_Injected(nint _unity_self, in Rect screenRect, GUIContent content, in Vector2 textSize, out Vector2 ret) { }

	[FreeFunction(Name = "GUIStyle_Bindings::IsTooltipActive")]
	internal static bool IsTooltipActive(string tooltip) { }

	private static bool IsTooltipActive_Injected(ref ManagedSpanWrapper tooltip) { }

	public void set_alignment(TextAnchor value) { }

	private static void set_alignment_Injected(nint _unity_self, TextAnchor value) { }

	public void set_border(RectOffset value) { }

	public void set_contentOffset(Vector2 value) { }

	private static void set_contentOffset_Injected(nint _unity_self, in Vector2 value) { }

	public void set_fontSize(int value) { }

	private static void set_fontSize_Injected(nint _unity_self, int value) { }

	internal void set_Internal_clipOffset(Vector2 value) { }

	private static void set_Internal_clipOffset_Injected(nint _unity_self, in Vector2 value) { }

	public void set_margin(RectOffset value) { }

	public void set_name(string value) { }

	public void set_padding(RectOffset value) { }

	internal void set_rawName(string value) { }

	private static void set_rawName_Injected(nint _unity_self, ref ManagedSpanWrapper value) { }

	public void set_stretchHeight(bool value) { }

	private static void set_stretchHeight_Injected(nint _unity_self, bool value) { }

	public void set_wordWrap(bool value) { }

	private static void set_wordWrap_Injected(nint _unity_self, bool value) { }

	[FreeFunction(Name = "GUIStyle::SetDefaultFont")]
	internal static void SetDefaultFont(Font font) { }

	private static void SetDefaultFont_Injected(nint font) { }

	[FreeFunction(Name = "GUIStyle_Bindings::SetMouseTooltip")]
	internal static void SetMouseTooltip(string tooltip, Rect screenRect) { }

	private static void SetMouseTooltip_Injected(ref ManagedSpanWrapper tooltip, in Rect screenRect) { }

	public override string ToString() { }

}

