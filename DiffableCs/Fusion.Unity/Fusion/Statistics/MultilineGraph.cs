namespace Fusion.Statistics;

[RequireComponent(typeof(RawImage))]
public class MultilineGraph : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public MultilineGraph <>4__this; //Field offset: 0x10
		public int index; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		internal void <AddLine>b__0(bool visible) { }

	}

	[CompilerGenerated]
	private sealed class <MoveToPosition>d__33 : Func<string, string>, T, Func<StylePropertyId, StylePropertyName>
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
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <MoveToPosition>d__33(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum RangeType : int
	{
		DefaultOnly = null,
		Adaptive = null,
		Sticky = null,
	}

	[Header("Shader")]
	[SerializeField]
	private Color _backgroundColor; //Field offset: 0x20
	[Range(0.01, 0.1)]
	[SerializeField]
	private float _lineWidth; //Field offset: 0x30
	[Range(0.01, 0.1)]
	[SerializeField]
	private float _thresholdWidth; //Field offset: 0x34
	[SerializeField]
	private bool _useFullPrecision; //Field offset: 0x38
	[Header("Range Settings")]
	[SerializeField]
	private float _defaultMin; //Field offset: 0x3C
	[SerializeField]
	private float _defaultMax; //Field offset: 0x40
	[SerializeField]
	private RangeType _rangeType; //Field offset: 0x44
	[SerializeField]
	private float _rangePadding; //Field offset: 0x48
	[Header("UI")]
	[SerializeField]
	private Text HeaderText; //Field offset: 0x50
	[SerializeField]
	private Text RangeUpper; //Field offset: 0x58
	[SerializeField]
	private Text RangeLower; //Field offset: 0x60
	[SerializeField]
	private GameObject _legendItemPrefab; //Field offset: 0x68
	[SerializeField]
	private VerticalLayoutGroup _linesLegendHolder; //Field offset: 0x70
	[SerializeField]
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

