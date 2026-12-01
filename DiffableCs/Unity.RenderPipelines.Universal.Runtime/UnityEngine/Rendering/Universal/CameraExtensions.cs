namespace UnityEngine.Rendering.Universal;

public static class CameraExtensions
{

	public static void DestroyVolumeStack(Camera camera) { }

	public static void DestroyVolumeStack(Camera camera, UniversalAdditionalCameraData cameraData) { }

	public static UniversalAdditionalCameraData GetUniversalAdditionalCameraData(Camera camera) { }

	public static VolumeFrameworkUpdateMode GetVolumeFrameworkUpdateMode(Camera camera) { }

	internal static void GetVolumeLayerMaskAndTrigger(Camera camera, UniversalAdditionalCameraData cameraData, out LayerMask layerMask, out Transform trigger) { }

	public static void SetVolumeFrameworkUpdateMode(Camera camera, VolumeFrameworkUpdateMode mode) { }

	public static void UpdateVolumeStack(Camera camera) { }

	public static void UpdateVolumeStack(Camera camera, UniversalAdditionalCameraData cameraData) { }

}

