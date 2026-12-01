namespace UnityEngine.UIElements;

public static class VisualElementExtensions
{

	public static void AddManipulator(VisualElement ele, IManipulator manipulator) { }

	public static Rect ChangeCoordinatesTo(VisualElement src, VisualElement dest, Rect rect) { }

	internal static Ray ChangeCoordinatesTo(VisualElement src, VisualElement dest, Ray ray) { }

	internal static Vector2 ChangeCoordinatesTo_2D(VisualElement src, VisualElement dest, Vector2 point) { }

	internal static Vector2 ChangeCoordinatesTo_3D(VisualElement src, VisualElement dest, Vector2 point) { }

	public static IPanelComponent FindRootPanelComponent(VisualElement element) { }

	internal static bool IntersectLocalRay(VisualElement ve, Ray localRay, out Vector3 localPoint) { }

	internal static bool IntersectWorldRay(VisualElement ve, Ray worldRay, out float distance, out Vector3 localPoint) { }

	internal static Ray LocalToWorld(VisualElement ele, Ray r) { }

	public static void RemoveManipulator(VisualElement ele, IManipulator manipulator) { }

	internal static Ray TransformRay(Matrix4x4 m, Ray ray) { }

	public static Vector2 WorldToLocal(VisualElement ele, Vector2 p) { }

	public static Rect WorldToLocal(VisualElement ele, Rect r) { }

	internal static Ray WorldToLocal(VisualElement ele, Ray r) { }

	internal static Vector3 WorldToLocal3D(VisualElement ele, Vector3 p) { }

}

