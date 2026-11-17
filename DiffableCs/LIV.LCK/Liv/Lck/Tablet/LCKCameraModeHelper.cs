namespace Liv.Lck.Tablet;

public class LCKCameraModeHelper : MonoBehaviour
{
	[SerializeField]
	private CameraMode _cameraMode; //Field offset: 0x20
	[SerializeField]
	private LCKSettingsButtonsController _settingsButtonsController; //Field offset: 0x28

	public LCKCameraModeHelper() { }

	public void SetCameraMode(bool isSelected) { }

}

