namespace UnityEngine.InputSystem.Controls;

public class AxisControl
{
	private sealed class <get_patterns>d__4 : T, IList<AchievementDefinition>, T, IList<BezierPoint>, T
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<string, object> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		public InputDeviceMatcher <>4__this; //Field offset: 0x30
		public InputDeviceMatcher <>3__<>4__this; //Field offset: 0x38
		private int <count>5__2; //Field offset: 0x40
		private int <i>5__3; //Field offset: 0x44

		private KeyValuePair<string, object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 92
		}

		public <get_patterns>d__4(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<KeyValuePair<string, object>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.GetEnumerator() { }

		private KeyValuePair<string, object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public Clamp clamp; //Field offset: 0x104
	public float clampMin; //Field offset: 0x108
	public float clampMax; //Field offset: 0x10C
	public float clampConstant; //Field offset: 0x110
	public bool invert; //Field offset: 0x114
	public bool normalize; //Field offset: 0x115
	public float normalizeMin; //Field offset: 0x118
	public float normalizeMax; //Field offset: 0x11C
	public float normalizeZero; //Field offset: 0x120
	public bool scale; //Field offset: 0x124
	public float scaleFactor; //Field offset: 0x128

	public AxisControl() { }

	protected override FourCC CalculateOptimizedControlDataType() { }

	public override bool CompareValue(void* firstStatePtr, void* secondStatePtr) { }

	public override float EvaluateMagnitude(void* statePtr) { }

	private float EvaluateMagnitude(float value) { }

	protected override void FinishSetup() { }

	protected float Preprocess(float value) { }

	public override float ReadUnprocessedValueFromState(void* statePtr) { }

	private float Unpreprocess(float value) { }

	public override void WriteValueIntoState(float value, void* statePtr) { }

}

