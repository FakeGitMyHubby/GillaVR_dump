namespace UnityEngine.XR.OpenXR.Features.Interactions;

public static class EyeTrackingUsages
{
	public static InputFeatureUsage<Vector3> gazePosition; //Field offset: 0x0
	public static InputFeatureUsage<Quaternion> gazeRotation; //Field offset: 0x8

	private static EyeTrackingUsages() { }

}

