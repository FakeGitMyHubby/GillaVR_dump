namespace UnityEngine.Rendering;

internal static class LODRenderingUtils
{

	public static float CalculateFOVHalfAngle(float fieldOfView) { }

	public static float CalculateLODDistance(float relativeScreenHeight, float size) { }

	public static float CalculateMeshLodConstant(LODParameters lodParams, float screenRelativeMetric, float meshLodThreshold) { }

	public static float CalculatePerspectiveDistance(Vector3 objPosition, Vector3 camPosition, float sqrScreenRelativeMetric) { }

	public static float CalculateScreenRelativeMetricNoBias(LODParameters lodParams) { }

	public static float CalculateSqrPerspectiveDistance(Vector3 objPosition, Vector3 camPosition, float sqrScreenRelativeMetric) { }

	public static Vector3 GetWorldReferencePoint(LODGroup lodGroup) { }

	public static float GetWorldSpaceScale(LODGroup lodGroup) { }

	public static float GetWorldSpaceSize(LODGroup lodGroup) { }

}

