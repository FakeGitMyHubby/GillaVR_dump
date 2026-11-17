namespace Liv.Lck;

public interface ILckCamera
{

	public string CameraId
	{
		 get { } //Length: 0
	}

	public void ActivateCamera(RenderTexture renderTexture) { }

	public void DeactivateCamera() { }

	public string get_CameraId() { }

	public Camera GetCameraComponent() { }

}

