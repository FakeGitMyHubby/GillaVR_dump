namespace Liv.Lck.UI;

public class LckSlider : MonoBehaviour
{
	[SerializeField]
	private string _name; //Field offset: 0x20
	[SerializeField]
	private Slider _slider; //Field offset: 0x28
	[SerializeField]
	private float _defaultValue; //Field offset: 0x30
	[SerializeField]
	private float _minValue; //Field offset: 0x34
	[SerializeField]
	private float _maxValue; //Field offset: 0x38
	[SerializeField]
	private bool _isInt; //Field offset: 0x3C
	[SerializeField]
	private int _precision; //Field offset: 0x40
	[SerializeField]
	private float _valueMultiplier; //Field offset: 0x44
	[SerializeField]
	private TextMeshProUGUI _valueText; //Field offset: 0x48
	[SerializeField]
	private TextMeshProUGUI _typeText; //Field offset: 0x50
	[CompilerGenerated]
	private Action<float> OnValueChanged; //Field offset: 0x58

	public event Action<float> OnValueChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public float Value
	{
		 get { } //Length: 52
	}

	public LckSlider() { }

	[CompilerGenerated]
	public void add_OnValueChanged(Action<float> value) { }

	public void ChangeValue(float value) { }

	public float get_Value() { }

	private float GetValue() { }

	private void OnValidate() { }

	[CompilerGenerated]
	public void remove_OnValueChanged(Action<float> value) { }

	private void Start() { }

	private void UpdateValueText() { }

}

