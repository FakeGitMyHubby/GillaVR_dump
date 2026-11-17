namespace Liv.Lck.UI;

public class LckButton : MonoBehaviour, IComparer<T>, T, IComparer<T>, T, IComparer<T>
{
	[Header("Settings")]
	[SerializeField]
	private string _name; //Field offset: 0x20
	[SerializeField]
	private LckButtonColors _colors; //Field offset: 0x28
	[Header("References")]
	[SerializeField]
	private TextMeshProUGUI _labelText; //Field offset: 0x30
	[SerializeField]
	private Image _iconImage; //Field offset: 0x38
	[SerializeField]
	private Renderer _renderer; //Field offset: 0x40
	[SerializeField]
	private RectTransform _visuals; //Field offset: 0x48
	[SerializeField]
	private Button _button; //Field offset: 0x50
	[Header("Audio")]
	[SerializeField]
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

