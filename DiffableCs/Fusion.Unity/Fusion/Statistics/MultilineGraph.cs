namespace Fusion.Statistics;

public class MultilineGraph : MonoBehaviour
{
	private sealed class <>c__DisplayClass20_0
	{
		public MultilineGraph <>4__this; //Field offset: 0x10
		public int index; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		internal void <AddLine>b__0(bool visible) { }

	}

	private sealed class <MoveToPosition>d__33 : T, List<HitboxRoot>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FusionStatisticsRoot <>4__this; //Field offset: 0x20
		public Vector2 target; //Field offset: 0x28
		public float duration; //Field offset: 0x30
		private float <time>5__2; //Field offset: 0x34
		private Vector2 <startPosition>5__3; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <MoveToPosition>d__33(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public enum RangeType : int
	{
		DefaultOnly = null,
		Adaptive = null,
		Sticky = null,
	}

	private Color _backgroundColor; //Field offset: 0x20
	private float _lineWidth; //Field offset: 0x30
	private float _thresholdWidth; //Field offset: 0x34
	private bool _useFullPrecision; //Field offset: 0x38
	private float _defaultMin; //Field offset: 0x3C
	private float _defaultMax; //Field offset: 0x40
	private RangeType _rangeType; //Field offset: 0x44
	private float _rangePadding; //Field offset: 0x48
	private Text HeaderText; //Field offset: 0x50
	private Text RangeUpper; //Field offset: 0x58
	private Text RangeLower; //Field offset: 0x60
	private GameObject _legendItemPrefab; //Field offset: 0x68
	private VerticalLayoutGroup _linesLegendHolder; //Field offset: 0x70
	private VerticalLayoutGroup _thresholdLegendHolder; //Field offset: 0x78
	private Material _material; //Field offset: 0x80
	private MultilineGraphData _graphData; //Field offset: 0x88
	private RawImage _rawImage; //Field offset: 0x90

	public MultilineGraph() { }

	public int AddLine(Color color, string label = null) { }

	public int AddThreshold(float value, Color color, string label) { }

	public bool AddValue(int lineIndex, float value) { }

	private void Awake() { }

	private void OnDestroy() { }

	public void RefreshDisplay() { }

	public void SetLineVisible(int index, bool visible) { }

	public bool SetThresholdValue(int index, float value) { }

	public void SetThresholdVisible(int index, bool visible) { }

}

