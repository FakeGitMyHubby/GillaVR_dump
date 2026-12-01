namespace Liv.Lck.UI;

public class LckToggle : MonoBehaviour, List<Widget>, T, List<DropdownItem>, T, List<EarlyInitFunction>
{
	private string _name; //Field offset: 0x20
	private Sprite _icon; //Field offset: 0x28
	private Sprite _iconOn; //Field offset: 0x30
	private Tuple<Sprite, Sprite> _defaultIcons; //Field offset: 0x38
	private LckButtonColors _colors; //Field offset: 0x40
	private LckButtonColors _colorsOn; //Field offset: 0x48
	private Tuple<LckButtonColors, LckButtonColors> _defaultColors; //Field offset: 0x50
	private Vector3 _togglePressedPosition; //Field offset: 0x58
	private bool _stayPressedDownWhenToggled; //Field offset: 0x64
	private TextMeshProUGUI _labelText; //Field offset: 0x68
	private Renderer _renderer; //Field offset: 0x70
	private RectTransform _visuals; //Field offset: 0x78
	private Image _iconImage; //Field offset: 0x80
	private Toggle _toggle; //Field offset: 0x88
	private LckDiscreetAudioController _audioController; //Field offset: 0x90
	private bool _collided; //Field offset: 0x98
	private GameObject _clickedObject; //Field offset: 0xA0
	private MaterialPropertyBlock _propertyBlock; //Field offset: 0xA8
	private int _colorId; //Field offset: 0xB0
	private bool <IsDisabled>k__BackingField; //Field offset: 0xB4

	public bool IsDisabled
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public LckToggle() { }

	private void Awake() { }

	public bool get_IsDisabled() { }

	private bool IsValidTap(Vector3 tapPosition) { }

	private void OnApplicationFocus(bool focus) { }

	public void OnPointerDown(PointerEventData eventData) { }

	public void OnPointerEnter(PointerEventData eventData) { }

	public void OnPointerExit(PointerEventData eventData) { }

	public void OnPointerUp(PointerEventData eventData) { }

	public void OnToggleValueChanged(bool value) { }

	private void OnTriggerEnter(Collider other) { }

	private void OnTriggerExit(Collider other) { }

	private void OnValidate() { }

	public void RestoreDefaultColors() { }

	public void RestoreDefaultIcons() { }

	public void RestoreToggleState() { }

	private void set_IsDisabled(bool value) { }

	public void SetCustomColors(LckButtonColors colors, LckButtonColors colorsOn) { }

	public void SetCustomIcons(Sprite icon, Sprite iconOn) { }

	public void SetDisabledState(bool usePressedPosition = null) { }

	private void SetMeshColor(Color color) { }

	public void SetToggleVisualsOff() { }

	public void SetToggleVisualsOn() { }

	private void Start() { }

	private void ValidateColors() { }

	private void ValidateIcon() { }

	private void ValidateMeshColors() { }

}

