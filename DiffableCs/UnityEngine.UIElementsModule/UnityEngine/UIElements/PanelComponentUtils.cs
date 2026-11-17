namespace UnityEngine.UIElements;

internal static class PanelComponentUtils
{

	public static void ComputeNestedTransform(Transform transform, Transform parentTransform, Vector2 pivotOffset, Vector2 parentPivotOffset, float pixelsPerUnit, out Matrix4x4 matrix) { }

	public static void ComputeParentTransform(Vector2 pivotOffset, float pixelsPerUnit, out Matrix4x4 matrix) { }

	internal static Vector3 GetPanelPosition(GameObject gameObject, IEventHandler pickedElement, Ray worldRay) { }

	public static Vector2 GetPivotAsPercent(Pivot origin) { }

	public static bool IsTransformControlledByGameObject(IPanelComponent panelComponent) { }

	public static bool IsValidBounds(in Bounds b) { }

	public static Bounds LocalBoundsFromPivotSource(VisualElement root, PivotReferenceSize pivotReferenceSize) { }

	public static Bounds SanitizeRendererBounds(Bounds b) { }

	public static Matrix4x4 ScaleAndFlipMatrix(float pixelsPerUnit) { }

	public static Matrix4x4 TransformToGameObjectMatrix(Vector2 pivotOffset, float pixelsPerUnit) { }

}

