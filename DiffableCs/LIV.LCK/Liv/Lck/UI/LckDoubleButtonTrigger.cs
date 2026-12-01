namespace Liv.Lck.UI;

public class LckDoubleButtonTrigger : MonoBehaviour, List<BindingData>, T, List<BindingData>, T, List<BindingData>
{
	private Action<bool> OnDown; //Field offset: 0x20
	private Action<bool> OnEnter; //Field offset: 0x28
	private Action<bool, bool> OnUp; //Field offset: 0x30
	private Action<bool> OnExit; //Field offset: 0x38
	private bool _isUsingColliders; //Field offset: 0x40
	private bool _isIncreaseButton; //Field offset: 0x41
	private Image _background; //Field offset: 0x48
	private Image _icon; //Field offset: 0x50
	private bool _hasCollided; //Field offset: 0x58

	public event Action<bool> OnDown
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<bool> OnEnter
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<bool> OnExit
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<bool, bool> OnUp
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public LckDoubleButtonTrigger() { }

	public void add_OnDown(Action<bool> value) { }

	public void add_OnEnter(Action<bool> value) { }

	public void add_OnExit(Action<bool> value) { }

	public void add_OnUp(Action<bool, bool> value) { }

	private bool IsValidTap(Vector3 tapPosition) { }

	public void OnPointerDown(PointerEventData eventData) { }

	public void OnPointerEnter(PointerEventData eventData) { }

	public void OnPointerExit(PointerEventData eventData) { }

	public void OnPointerUp(PointerEventData eventData) { }

	private void OnTriggerEnter(Collider other) { }

	private void OnTriggerExit(Collider other) { }

	public void remove_OnDown(Action<bool> value) { }

	public void remove_OnEnter(Action<bool> value) { }

	public void remove_OnExit(Action<bool> value) { }

	public void remove_OnUp(Action<bool, bool> value) { }

	public void SetBackgroundColor(Color color) { }

	public void SetIconColor(Color color) { }

}

