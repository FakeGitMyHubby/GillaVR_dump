namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Toggle Group", 31)]
[DisallowMultipleComponent]
[UGUIHelpURL("ToggleGroup")]
public class ToggleGroup : UIBehaviour
{
	public class ToggleEvent
	{

		public ToggleEvent() { }

	}

	[SerializeField]
	private bool m_AllowSwitchOff; //Field offset: 0x20
	protected List<Toggle> m_Toggles; //Field offset: 0x28

	public bool allowSwitchOff
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected ToggleGroup() { }

	public IEnumerable<Toggle> ActiveToggles() { }

	public bool AnyTogglesOn() { }

	public void EnsureValidState() { }

	public bool get_allowSwitchOff() { }

	public Toggle GetFirstActiveToggle() { }

	public void NotifyToggleOn(Toggle toggle, bool sendCallback = null) { }

	protected override void OnEnable() { }

	public void RegisterToggle(Toggle toggle) { }

	public void set_allowSwitchOff(bool value) { }

	public void SetAllTogglesOff(bool sendCallback = null) { }

	protected override void Start() { }

	public void UnregisterToggle(Toggle toggle) { }

	private void ValidateToggleIsInGroup(Toggle toggle) { }

}

