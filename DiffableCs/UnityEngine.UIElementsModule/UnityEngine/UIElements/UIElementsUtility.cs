namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule", "UnityEditor.GraphToolkitModule"})]
internal static class UIElementsUtility
{
	private static Dictionary<EntityId, Panel> s_UIElementsCache; //Field offset: 0x0
	internal static Color editorPlayModeTintColor; //Field offset: 0x8
	internal static float singleLineHeight; //Field offset: 0x18
	internal static bool s_EnableOSXContextualMenuEventsOnNonOSXPlatforms; //Field offset: 0x1C
	internal static List<Panel> s_PanelsIterationList; //Field offset: 0x20
	internal static char[] s_Modifiers; //Field offset: 0x28
	internal static readonly HashSet<StyleSheet> s_StyleSheetsRequiringRebuilding; //Field offset: 0x30
	internal static readonly HashSet<string> s_ReimportedStyleSheetsPath; //Field offset: 0x38
	internal static readonly List<StyleSheet> s_StyleSheetsRebuildList; //Field offset: 0x40
	internal static readonly List<string> s_ReimportedStyleSheetsPathList; //Field offset: 0x48

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.GraphToolkitModule"})]
	public static bool isOSXContextualMenuPlatform
	{
		 get { } //Length: 156
	}

	private static UIElementsUtility() { }

	public static bool get_isOSXContextualMenuPlatform() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal static void GetAllPanels(List<Panel> panels, ContextType contextType) { }

	internal static Enumerator<EntityId, Panel> GetPanelsIterator() { }

	internal static void MarkStyleSheetAsChanged(StyleSheet styleSheet) { }

	internal static float PixelsPerUnitScaleForElement(VisualElement ve, Sprite sprite) { }

	internal static void RebuildDirtyStyleSheets() { }

	public static void RegisterCachedPanel(EntityId entityId, Panel panel) { }

	public static void RemoveCachedPanel(EntityId entityId) { }

	public static bool TryGetPanel(EntityId entityId, out Panel panel) { }

}

