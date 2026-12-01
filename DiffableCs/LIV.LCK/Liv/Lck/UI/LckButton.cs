namespace Liv.Lck.UI;

public class LckButton : MonoBehaviour, T, List<SerializedDataOverrideRange>, T, List<SerializedDataOverrideRange>, T
{
	private string _name; //Field offset: 0x20
	private LckButtonColors _colors; //Field offset: 0x28
	private TextMeshProUGUI _labelText; //Field offset: 0x30
	private Image _iconImage; //Field offset: 0x38
	private Renderer _renderer; //Field offset: 0x40
	private RectTransform _visuals; //Field offset: 0x48
	private Button _button; //Field offset: 0x50
	private LckDiscreetAudioController _audioController; //Field offset: 0x58
	private GameObject _clickedObject; //Field offset: 0x60
	private bool _hasCollided; //Field offset: 0x68
	private MaterialPropertyBlock _propertyBlock; //Field offset: 0x70
	private int _colorId; //Field offset: 0x78
	private bool _isDisabled; //Field offset: 0x7C

	public LckButton() { }

	private void Awake() { }

	private bool IsValidTap(Vector3 tapPosition) { }

	private void OnApplicationFocus(bool focus) { }

	public void OnPointerDown(PointerEventData eventData) { }

	public void OnPointerEnter(PointerEventData eventData) { }

	public void OnPointerExit(PointerEventData eventData) { }

	public void OnPointerUp(PointerEventData eventData) { }

	private void OnTriggerEnter(Collider other) { }

	private void OnTriggerExit(Collider other) { }

	private void OnValidate() { }

	public void SetIsDisabled(bool isDisabled) { }

	public void SetLabelText(string text) { }

	private void SetMeshColor(Color color) { }

}

