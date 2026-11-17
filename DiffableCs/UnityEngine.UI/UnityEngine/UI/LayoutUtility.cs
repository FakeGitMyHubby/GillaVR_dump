namespace UnityEngine.UI;

public static class LayoutUtility
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Component> <>9__10_0; //Field offset: 0x8
		public static UnityAction<Component> <>9__12_0; //Field offset: 0x10
		public static UnityAction<Component> <>9__12_1; //Field offset: 0x18
		public static UnityAction<Component> <>9__12_2; //Field offset: 0x20
		public static UnityAction<Component> <>9__12_3; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal LayoutRebuilder <.cctor>b__5_0() { }

		internal void <.cctor>b__5_1(LayoutRebuilder x) { }

		internal void <Rebuild>b__12_0(Component e) { }

		internal void <Rebuild>b__12_1(Component e) { }

		internal void <Rebuild>b__12_2(Component e) { }

		internal void <Rebuild>b__12_3(Component e) { }

		internal bool <StripDisabledBehavioursFromList>b__10_0(Component e) { }

	}


	public static float GetFlexibleHeight(RectTransform rect) { }

	public static float GetFlexibleSize(RectTransform rect, int axis) { }

	public static float GetFlexibleWidth(RectTransform rect) { }

	public static float GetLayoutProperty(RectTransform rect, Func<ILayoutElement, float> property, float defaultValue) { }

	public static float GetLayoutProperty(RectTransform rect, Func<ILayoutElement, float> property, float defaultValue, out ILayoutElement source) { }

	public static float GetMinHeight(RectTransform rect) { }

	public static float GetMinSize(RectTransform rect, int axis) { }

	public static float GetMinWidth(RectTransform rect) { }

	public static float GetPreferredHeight(RectTransform rect) { }

	public static float GetPreferredSize(RectTransform rect, int axis) { }

	public static float GetPreferredWidth(RectTransform rect) { }

}

