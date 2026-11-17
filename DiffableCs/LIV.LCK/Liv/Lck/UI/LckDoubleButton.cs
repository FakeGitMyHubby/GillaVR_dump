namespace Liv.Lck.UI;

public class LckDoubleButton : MonoBehaviour
{
	[CompilerGenerated]
	private Action<float> OnValueChanged; //Field offset: 0x20
	[Header("Settings")]
	[SerializeField]
	private LckButtonColors _colors; //Field offset: 0x28
	[SerializeField]
	private int _maxValue; //Field offset: 0x30
	[SerializeField]
	private int _minValue; //Field offset: 0x34
	[SerializeField]
	private int _currentValue; //Field offset: 0x38
	[SerializeField]
	private int _increment; //Field offset: 0x3C
	[Header("References")]
	[SerializeField]
	private LckDoubleButtonTrigger _increase; //Field offset: 0x40
	[SerializeField]
	private LckDoubleButtonTrigger _decrease; //Field offset: 0x48
	[SerializeField]
	private Transform _visuals; //Field offset: 0x50
	[SerializeField]
	private TMP_Text _valueText; //Field offset: 0x58
	[Header("Audio")]
	[SerializeField]
	private LckDiscreetAudioController _audioController; //Field offset: 0x60

	public event Action<float> OnValueChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public float Value
	{
		 get { } //Length: 12
	}

	public LckDoubleButton() { }

	[CompilerGenerated]
	public void add_OnValueChanged(Action<float> value) { }

	private bool CheckIfValueIsMinOrMax(bool isIncrease) { }

	public float get_Value() { }

	private void OnApplicationFocus(bool focus) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnEnter(bool isIncrease) { }

	public void OnExit(bool isIncrease) { }

	public void OnPressDown(bool isIncrease) { }

	public void OnPressUp(bool isIncrease, bool usingCollider = null) { }

	private void OnValidate() { }

	[CompilerGenerated]
	public void remove_OnValueChanged(Action<float> value) { }

	private void SetMinMaxVisuals() { }

	private void UpdateValueText(string text) { }

}

