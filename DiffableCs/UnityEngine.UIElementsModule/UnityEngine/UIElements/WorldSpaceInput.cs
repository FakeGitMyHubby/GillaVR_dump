namespace UnityEngine.UIElements;

internal static class WorldSpaceInput
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Camera> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Update>b__3_0(Camera a, Camera b) { }

	}


	internal static Bounds GetPicking3DLocalBounds(VisualElement ve) { }

	internal static Bounds GetPicking3DWorldBounds(VisualElement ve) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"Assembly-CSharp-testable"})]
	internal static VisualElement PerformPick(VisualElement root, Ray ray, List<VisualElement> outResults) { }

	private static VisualElement PerformPick2D(VisualElement root, Ray ray, List<VisualElement> outResults) { }

	private static VisualElement PerformPick3D(VisualElement root, Ray ray, List<VisualElement> outResults) { }

	internal static VisualElement Pick_Internal(IPanelComponent panelComponent, Ray documentRay, List<VisualElement> outResults = null) { }

	public static VisualElement Pick3D(IPanelComponent panelComponent, Ray worldRay, out float distance) { }

	public static VisualElement Pick3D(IPanel panel, Ray panelRay, List<VisualElement> outResults = null) { }

	public static VisualElement Pick3D(VisualElement rootVisualElement, Ray localRay, List<VisualElement> outResults = null) { }

	public static PickResult PickDocument3D(Ray worldRay, float maxDistance = null, int layerMask = null) { }

}

