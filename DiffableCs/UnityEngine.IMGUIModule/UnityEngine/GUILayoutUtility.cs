namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUILayoutUtility.bindings.h")]
public class GUILayoutUtility
{
	internal enum Type : int
	{
		fixedWidth = null,
		fixedHeight = null,
		minWidth = null,
		maxWidth = null,
		minHeight = null,
		maxHeight = null,
		stretchWidth = null,
		stretchHeight = null,
		alignStart = null,
		alignMiddle = null,
		alignEnd = null,
		alignJustify = null,
		equalSize = null,
		spacing = null,
	}

	private static readonly Dictionary<EntityId, LayoutCache> s_StoredLayouts; //Field offset: 0x0
	private static readonly Dictionary<int, LayoutCache> s_StoredWindows; //Field offset: 0x8
	internal static LayoutCache current; //Field offset: 0x10
	internal static readonly Rect kDummyRect; //Field offset: 0x18
	[CompilerGenerated]
	private static int <unbalancedgroupscount>k__BackingField; //Field offset: 0x28

	internal static int unbalancedgroupscount
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 92
	}

	private static GUILayoutUtility() { }

	internal static void Begin(EntityId instanceID) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void BeginContainer(LayoutCache cache) { }

	internal static GUILayoutGroup BeginLayoutArea(GUIStyle style, Type layoutType) { }

	internal static GUILayoutGroup BeginLayoutGroup(GUIStyle style, GUILayoutOption[] options, Type layoutType) { }

	internal static void BeginWindow(int windowID, GUIStyle style, GUILayoutOption[] options) { }

	private static GUILayoutGroup CreateGUILayoutGroupInstanceOfType(Type LayoutType) { }

	private static Rect DoGetRect(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	internal static void EndLayoutArea() { }

	internal static void EndLayoutGroup() { }

	[CompilerGenerated]
	internal static int get_unbalancedgroupscount() { }

	internal static LayoutCache GetLayoutCache(EntityId id) { }

	internal static LayoutCache GetLayoutCacheWindow(int id) { }

	public static Rect GetRect(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	private static Rect Internal_GetWindowRect(int windowID) { }

	private static void Internal_GetWindowRect_Injected(int windowID, out Rect ret) { }

	private static void Internal_MoveWindow(int windowID, Rect r) { }

	private static void Internal_MoveWindow_Injected(int windowID, in Rect r) { }

	internal static void Layout() { }

	internal static void LayoutFreeGroup(GUILayoutGroup toplevel) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void LayoutFromContainer(float w, float h) { }

	internal static void LayoutFromEditorWindow() { }

	private static void LayoutSingleGroup(GUILayoutGroup i) { }

	internal static void RemoveSelectedIdListLayout(EntityId ownerEntityId) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static LayoutCache SelectIDListLayout(EntityId ownerEntityId) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static LayoutCache SelectIDListWindow(int id) { }

	[CompilerGenerated]
	internal static void set_unbalancedgroupscount(int value) { }

}

