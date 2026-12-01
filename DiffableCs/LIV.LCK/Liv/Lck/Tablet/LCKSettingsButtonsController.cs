namespace Liv.Lck.Tablet;

public class LCKSettingsButtonsController : MonoBehaviour
{
	private Action<CameraMode> <OnCameraModeChanged>k__BackingField; //Field offset: 0x20
	private GameObject _selfieSettings; //Field offset: 0x28
	private GameObject _firstPersonSettings; //Field offset: 0x30
	private GameObject _thirdPersonSettings; //Field offset: 0x38
	private GameObject _headsetViewSettings; //Field offset: 0x40
	private ToggleGroup _toggleGroup; //Field offset: 0x48
	private Toggle _selfieToggle; //Field offset: 0x50
	private Toggle _firstPersonToggle; //Field offset: 0x58
	private Toggle _thirdPersonToggle; //Field offset: 0x60
	private Toggle _headsetViewToggle; //Field offset: 0x68
	private Dictionary<CameraMode, GameObject> _settingsDictionary; //Field offset: 0x70

	public Action<CameraMode> OnCameraModeChanged
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LCKSettingsButtonsController() { }

	private void Awake() { }

	public Action<CameraMode> get_OnCameraModeChanged() { }

	private void OnEnable() { }

	public void set_OnCameraModeChanged(Action<CameraMode> value) { }

	public void SwitchCameraModes(CameraMode mode) { }

}

