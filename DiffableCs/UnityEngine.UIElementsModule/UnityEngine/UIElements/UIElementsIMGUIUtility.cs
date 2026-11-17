namespace UnityEngine.UIElements;

internal static class UIElementsIMGUIUtility
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<BaseRuntimePanel> <>9__84_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__14_0(int displayIndex, int sortOrder) { }

		internal int <SortPanels>b__84_0(BaseRuntimePanel runtimePanelA, BaseRuntimePanel runtimePanelB) { }

	}

	private static Stack<IMGUIContainer> s_ContainerStack; //Field offset: 0x0

	private static UIElementsIMGUIUtility() { }

	internal static void BeginContainerGUI(LayoutCache cache, Event evt, IMGUIContainer container) { }

	internal static EventBase CreateEvent(Event systemEvent, EventType eventType) { }

	internal static void EndContainerGUI(Event evt, Rect layoutSize) { }

	private static bool EndContainerGUIFromException(Exception exception) { }

	internal static void MakeCurrentIMGUIContainerDirty() { }

	private static void ReleaseCapture() { }

	private static void TakeCapture() { }

}

