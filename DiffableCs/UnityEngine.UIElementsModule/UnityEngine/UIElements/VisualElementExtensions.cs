namespace UnityEngine.UIElements;

[Extension]
public static class VisualElementExtensions
{

	[Extension]
	public static void AddManipulator(VisualElement ele, IManipulator manipulator) { }

	[Extension]
	public static Rect ChangeCoordinatesTo(VisualElement src, VisualElement dest, Rect rect) { }

	[Extension]
	internal static Ray ChangeCoordinatesTo(VisualElement src, VisualElement dest, Ray ray) { }

	[Extension]
	internal static Vector2 ChangeCoordinatesTo_2D(VisualElement src, VisualElement dest, Vector2 point) { }

	[Extension]
	internal static Vector2 ChangeCoordinatesTo_3D(VisualElement src, VisualElement dest, Vector2 point) { }

	[Extension]
	public static IPanelComponent FindRootPanelComponent(VisualElement element) { }

	[Extension]
	internal static bool IntersectLocalRay(VisualElement ve, Ray localRay, out Vector3 localPoint) { }

	[Extension]
	internal static bool IntersectWorldRay(VisualElement ve, Ray worldRay, out float distance, out Vector3 localPoint) { }

	[Extension]
	internal static Ray LocalToWorld(VisualElement ele, Ray r) { }

	[Extension]
	public static void RemoveManipulator(VisualElement ele, IManipulator manipulator) { }

	[Extension]
	internal static Ray TransformRay(Matrix4x4 m, Ray ray) { }

	[Extension]
	public static Vector2 WorldToLocal(VisualElement ele, Vector2 p) { }

	[Extension]
	public static Rect WorldToLocal(VisualElement ele, Rect r) { }

	[Extension]
	internal static Ray WorldToLocal(VisualElement ele, Ray r) { }

	[Extension]
	internal static Vector3 WorldToLocal3D(VisualElement ele, Vector3 p) { }

}

