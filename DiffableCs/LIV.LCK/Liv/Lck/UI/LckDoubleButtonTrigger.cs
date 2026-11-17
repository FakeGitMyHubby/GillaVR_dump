namespace Liv.Lck.UI;

public class LckDoubleButtonTrigger : MonoBehaviour, T, IComparer<TKey>, T, IComparer<TValue>, T
{
	[CompilerGenerated]
	private Action<bool> OnDown; //Field offset: 0x20
	[CompilerGenerated]
	private Action<bool> OnEnter; //Field offset: 0x28
	[CompilerGenerated]
	private Action<bool, bool> OnUp; //Field offset: 0x30
	[CompilerGenerated]
	private Action<bool> OnExit; //Field offset: 0x38
	[SerializeField]
	private bool _isUsingColliders; //Field offset: 0x40
	[SerializeField]
	private bool _isIncreaseButton; //Field offset: 0x41
	[SerializeField]
	private Image _background; //Field offset: 0x48
	[SerializeField]
	private Image _icon; //Field offset: 0x50
	private bool _hasCollided; //Field offset: 0x58

	public event Action<bool> OnDown
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<bool> OnEnter
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<bool> OnExit
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<bool, bool> OnUp
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public LckDoubleButtonTrigger() { }

	[CompilerGenerated]
	public void add_OnDown(Action<bool> value) { }

	[CompilerGenerated]
	public void add_OnEnter(Action<bool> value) { }

	[CompilerGenerated]
	public void add_OnExit(Action<bool> value) { }

	[CompilerGenerated]
	public void add_OnUp(Action<bool, bool> value) { }

	private bool IsValidTap(Vector3 tapPosition) { }

	public void OnPointerDown(PointerEventData eventData) { }

	public void OnPointerEnter(PointerEventData eventData) { }

	public void OnPointerExit(PointerEventData eventData) { }

	public void OnPointerUp(PointerEventData eventData) { }

	private void OnTriggerEnter(Collider other) { }

	private void OnTriggerExit(Collider other) { }

	[CompilerGenerated]
	public void remove_OnDown(Action<bool> value) { }

	[CompilerGenerated]
	public void remove_OnEnter(Action<bool> value) { }

	[CompilerGenerated]
	public void remove_OnExit(Action<bool> value) { }

	[CompilerGenerated]
	public void remove_OnUp(Action<bool, bool> value) { }

	public void SetBackgroundColor(Color color) { }

	public void SetIconColor(Color color) { }

}

