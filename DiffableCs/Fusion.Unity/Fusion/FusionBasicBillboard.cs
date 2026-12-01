namespace Fusion;

public class FusionBasicBillboard : Behaviour
{
	private static float _lastCameraFindTime; //Field offset: 0x0
	private static Camera _currentCam; //Field offset: 0x8
	public Camera Camera; //Field offset: 0x20

	private Camera MainCamera
	{
		 get { } //Length: 140
		 set { } //Length: 80
	}

	public FusionBasicBillboard() { }

	private Camera get_MainCamera() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static void ResetStatics() { }

	private void set_MainCamera(Camera value) { }

	public void UpdateLookAt() { }

}

