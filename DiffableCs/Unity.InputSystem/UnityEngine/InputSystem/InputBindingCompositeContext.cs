namespace UnityEngine.InputSystem;

public struct InputBindingCompositeContext
{
	[CompilerGenerated]
	private sealed class <GetPartNames>d__12 : T10, T, T10, T, T10
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string composite; //Field offset: 0x28
		public string <>3__composite; //Field offset: 0x30
		private FieldInfo[] <>7__wrap1; //Field offset: 0x38
		private int <>7__wrap2; //Field offset: 0x40

		private string System.Collections.Generic.IEnumerator<System.String>.Current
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
		public <GetPartNames>d__12(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private struct DefaultComparer`1 : T
	{

		public int Compare(TValue x, TValue y) { }

	}

	public struct PartBinding
	{
		[CompilerGenerated]
		private int <part>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private InputControl <control>k__BackingField; //Field offset: 0x8

		public InputControl control
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public int part
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		[CompilerGenerated]
		[IsReadOnly]
		public InputControl get_control() { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_part() { }

		[CompilerGenerated]
		public void set_control(InputControl value) { }

		[CompilerGenerated]
		public void set_part(int value) { }

	}

	internal InputActionState m_State; //Field offset: 0x0
	internal int m_BindingIndex; //Field offset: 0x8

	public IEnumerable<PartBinding> controls
	{
		[IteratorStateMachine(typeof(<get_controls>d__2))]
		 get { } //Length: 128
	}

	public float EvaluateMagnitude(int partNumber) { }

	[IteratorStateMachine(typeof(<get_controls>d__2))]
	public IEnumerable<PartBinding> get_controls() { }

	public double GetPressTime(int partNumber) { }

	public TValue ReadValue(int partNumber) { }

	public TValue ReadValue(int partNumber, out InputControl sourceControl) { }

	public TValue ReadValue(int partNumber, TComparer comparer = null) { }

	public TValue ReadValue(int partNumber, out InputControl sourceControl, TComparer comparer = null) { }

	public void ReadValue(int partNumber, void* buffer, int bufferSize) { }

	public bool ReadValueAsButton(int partNumber) { }

	public object ReadValueAsObject(int partNumber) { }

}

