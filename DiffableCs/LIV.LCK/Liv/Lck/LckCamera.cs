namespace Liv.Lck;

public class LckCamera : MonoBehaviour, T
{
	private Camera _camera; //Field offset: 0x20
	private string _cameraId; //Field offset: 0x28

	public string CameraId
	{
		 get { } //Length: 8
	}

	public LckCamera() { }

	public void ActivateCamera(RenderTexture renderTexture) { }

	private void Awake() { }

	public void DeactivateCamera() { }

	public string get_CameraId() { }

	public Camera GetCameraComponent() { }

	private void OnDestroy() { }

}

