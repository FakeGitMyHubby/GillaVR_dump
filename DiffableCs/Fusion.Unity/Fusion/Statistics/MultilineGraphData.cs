namespace Fusion.Statistics;

public class MultilineGraphData : List<IAsyncLocal>
{
	public const int MaxThresholds = null; //Field offset: 0x0
	public const int MaxLines = null; //Field offset: 0x0
	public const int MaxSamples = null; //Field offset: 0x0
	private readonly int _dataTextureShaderPropertyID; //Field offset: 0x10
	private readonly int _thresholdsShaderPropertyID; //Field offset: 0x14
	private readonly int _maxSamplesShaderPropertyID; //Field offset: 0x18
	private readonly int _lineCountShaderPropertyID; //Field offset: 0x1C
	private readonly int _thresholdCountShaderPropertyID; //Field offset: 0x20
	private readonly int _minValueShaderPropertyID; //Field offset: 0x24
	private readonly int _maxValueShaderPropertyID; //Field offset: 0x28
	private readonly int _lineColorsShaderPropertyID; //Field offset: 0x2C
	private readonly int _thresholdColorsShaderPropertyID; //Field offset: 0x30
	private readonly int _writeIndicesShaderPropertyID; //Field offset: 0x34
	private readonly int _sampleCountsShaderPropertyID; //Field offset: 0x38
	private readonly int _lineVisibleShaderPropertyID; //Field offset: 0x3C
	private readonly int _thresholdVisibleShaderPropertyID; //Field offset: 0x40
	private Texture2D _dataTexture; //Field offset: 0x48
	private Color[] _dataPixels; //Field offset: 0x50
	private readonly int[] _writeIndices; //Field offset: 0x58
	private readonly int[] _sampleCounts; //Field offset: 0x60
	private readonly float[] _writeIndicesFloat; //Field offset: 0x68
	private readonly float[] _sampleCountsFloat; //Field offset: 0x70
	private readonly Color[] _lineColors; //Field offset: 0x78
	private readonly float[] _thresholds; //Field offset: 0x80
	private readonly Color[] _thresholdColors; //Field offset: 0x88
	private readonly float[] _lineVisible; //Field offset: 0x90
	private readonly float[] _thresholdVisible; //Field offset: 0x98
	private int _lineCount; //Field offset: 0xA0
	private int _thresholdCount; //Field offset: 0xA4
	private float _minValue; //Field offset: 0xA8
	private float _maxValue; //Field offset: 0xAC
	private float _defaultMinValue; //Field offset: 0xB0
	private float _defaultMaxValue; //Field offset: 0xB4
	private RangeType _rangeType; //Field offset: 0xB8
	private float _rangePadding; //Field offset: 0xBC
	private float _dataMin; //Field offset: 0xC0
	private float _dataMax; //Field offset: 0xC4
	private bool _rangeDirty; //Field offset: 0xC8
	private bool _dataDirty; //Field offset: 0xC9

	public int LineCount
	{
		 get { } //Length: 8
	}

	public float MaxValue
	{
		 get { } //Length: 8
	}

	public float MinValue
	{
		 get { } //Length: 8
	}

	public int ThresholdCount
	{
		 get { } //Length: 8
	}

	public MultilineGraphData(bool useFullPrecision) { }

	public int AddLine() { }

	public int AddThreshold() { }

	public bool AddValue(int lineIndex, float value) { }

	public void Apply() { }

	public void ApplyToMaterial(Material mat) { }

	public void Dispose() { }

	public int get_LineCount() { }

	public float get_MaxValue() { }

	public float get_MinValue() { }

	public int get_ThresholdCount() { }

	private void RecalculateDataRange() { }

	public void SetLineColor(int index, Color color) { }

	public void SetLineVisible(int index, bool visible) { }

	public void SetRange(float minValue, float maxValue, RangeType rangeType = null, float padding = null) { }

	public void SetThreshold(int index, float value, Color color) { }

	public bool SetThresholdValue(int index, float value) { }

	public void SetThresholdVisible(int index, bool visible) { }

}

