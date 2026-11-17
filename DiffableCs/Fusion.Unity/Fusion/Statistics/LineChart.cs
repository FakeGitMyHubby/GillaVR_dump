namespace Fusion.Statistics;

public class LineChart : MonoBehaviour, T, Func<StylePropertyName, StylePropertyId>
{
	private const int BUFFER_SAMPLES = null; //Field offset: 0x0
	[SerializeField]
	protected float _threshold; //Field offset: 0x20
	[SerializeField]
	protected RawImage _sourceImage; //Field offset: 0x28
	[SerializeField]
	protected Text _titleText; //Field offset: 0x30
	[SerializeField]
	protected Text _peakValueText; //Field offset: 0x38
	[SerializeField]
	protected Text _avgValueText; //Field offset: 0x40
	[SerializeField]
	protected Text _lastValueText; //Field offset: 0x48
	protected StatAccumulator _accumulator; //Field offset: 0x50
	private string _originalTitle; //Field offset: 0x68
	private string _labelFormat; //Field offset: 0x70
	private bool _forcePerUpdate; //Field offset: 0x78
	private float _lookUpTableMultiplier; //Field offset: 0x7C
	private readonly int _valuesShaderPropertyID; //Field offset: 0x80
	private readonly int _valueMinShaderPropertyID; //Field offset: 0x84
	private readonly int _valueMaxShaderPropertyID; //Field offset: 0x88
	private readonly int _thresholdShaderPropertyID; //Field offset: 0x8C
	private readonly int _baseBottomColorShaderPropertyID; //Field offset: 0x90
	private readonly int _baseTopColorShaderPropertyID; //Field offset: 0x94
	private readonly int _thresholdBottomColorShaderPropertyID; //Field offset: 0x98
	private readonly int _thresholdTopColorShaderPropertyID; //Field offset: 0x9C
	private readonly int _zeroIsTransparentShaderPropertyId; //Field offset: 0xA0
	private float[] _values; //Field offset: 0xA8
	private float[] _valuesToDispatch; //Field offset: 0xB0
	private int _headIndex; //Field offset: 0xB8
	private Material _material; //Field offset: 0xC0
	private string[][] _lookupTable; //Field offset: 0xC8
	private float _lastNonZeroValue; //Field offset: 0xD0

	public string Title
	{
		 set { } //Length: 156
	}

	public LineChart() { }

	public void AddValue(float value) { }

	public void Clear() { }

	public void DispatchValuesToShader() { }

	public void RefreshDisplay() { }

	public void set_Title(string value) { }

	public void SetColors(Gradient defaultGradient, Gradient thresholdGradient, bool zeroIsTransparent) { }

	public void SetThreshold(float threshold) { }

	public void Setup(string title, string[][] lookupTable, string labelFormat = null, bool forcePerUpdate = null, float lookUpTableMultiplier = null) { }

	private void UnityEngine.EventSystems.IPointerClickHandler.OnPointerClick(PointerEventData eventData) { }

}

