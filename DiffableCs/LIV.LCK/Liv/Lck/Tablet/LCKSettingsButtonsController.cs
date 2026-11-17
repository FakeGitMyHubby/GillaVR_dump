namespace Liv.Lck.Tablet;

public class LCKSettingsButtonsController : MonoBehaviour
{
	[CompilerGenerated]
	private Action<CameraMode> <OnCameraModeChanged>k__BackingField; //Field offset: 0x20
	[Header("Camera Mode Settings Groups")]
	[SerializeField]
	private GameObject _selfieSettings; //Field offset: 0x28
	[SerializeField]
	private GameObject _firstPersonSettings; //Field offset: 0x30
	[SerializeField]
	private GameObject _thirdPersonSettings; //Field offset: 0x38
	[SerializeField]
	private GameObject _headsetViewSettings; //Field offset: 0x40
	[Header("Toggle References")]
	[SerializeField]
	private ToggleGroup _toggleGroup; //Field offset: 0x48
	[SerializeField]
	private Toggle _selfieToggle; //Field offset: 0x50
	[SerializeField]
	private Toggle _firstPersonToggle; //Field offset: 0x58
	[SerializeField]
	private Toggle _thirdPersonToggle; //Field offset: 0x60
	[SerializeField]
	private Toggle _headsetViewToggle; //Field offset: 0x68
	private Dictionary<CameraMode, GameObject> _settingsDictionary; //Field offset: 0x70

	public Action<CameraMode> OnCameraModeChanged
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LCKSettingsButtonsController() { }

	private void Awake() { }

	[CompilerGenerated]
	public Action<CameraMode> get_OnCameraModeChanged() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void set_OnCameraModeChanged(Action<CameraMode> value) { }

	public void SwitchCameraModes(CameraMode mode) { }

}

