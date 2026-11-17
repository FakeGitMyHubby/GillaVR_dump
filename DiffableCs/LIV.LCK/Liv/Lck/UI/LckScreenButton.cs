namespace Liv.Lck.UI;

public class LckScreenButton : MonoBehaviour, IComparer<T>, T, IComparer<T>, T, IComparer<T>
{
	[Header("References")]
	[SerializeField]
	private LckButtonColors _colors; //Field offset: 0x20
	[SerializeField]
	private Button _button; //Field offset: 0x28
	[SerializeField]
	private Image _icon; //Field offset: 0x30
	[Header("Audio")]
	[SerializeField]
	private LckDiscreetAudioController _audioController; //Field offset: 0x38
	private bool _isDisabled; //Field offset: 0x40
	private bool _hasCollided; //Field offset: 0x41
	private GameObject _clickedObject; //Field offset: 0x48

	public LckScreenButton() { }

	public void DisableForDuration(float duration) { }

	private bool IsValidTap(Vector3 tapPosition) { }

	public void OnPointerDown(PointerEventData eventData) { }

	public void OnPointerEnter(PointerEventData eventData) { }

	public void OnPointerExit(PointerEventData eventData) { }

	public void OnPointerUp(PointerEventData eventData) { }

	private void OnTriggerEnter(Collider other) { }

	private void OnTriggerExit(Collider other) { }

	private void OnValidate() { }

	private void ReEnableButton() { }

	public void SetDefaultButtonColors() { }

	private void SetIconColor(Color color) { }

}

