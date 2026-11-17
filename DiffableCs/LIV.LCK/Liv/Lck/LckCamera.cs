namespace Liv.Lck;

[RequireComponent(typeof(Camera))]
public class LckCamera : MonoBehaviour, IComparable<DateTime>
{
	[SerializeField]
	private Camera _camera; //Field offset: 0x20
	[SerializeField]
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

