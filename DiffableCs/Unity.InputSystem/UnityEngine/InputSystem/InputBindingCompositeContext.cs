namespace UnityEngine.InputSystem;

public struct InputBindingCompositeContext
{
	private sealed class <GetPartNames>d__12 : T, IEquatable<Handle>, T, IEquatable<Hash128>, T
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
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <GetPartNames>d__12(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private struct DefaultComparer`1 : IEquatable<HashAlgorithmName>
	{

		public int Compare(TValue x, TValue y) { }

	}

	public struct PartBinding
	{
		private int <part>k__BackingField; //Field offset: 0x0
		private InputControl <control>k__BackingField; //Field offset: 0x8

		public InputControl control
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public int part
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public InputControl get_control() { }

		public int get_part() { }

		public void set_control(InputControl value) { }

		public void set_part(int value) { }

	}

	internal InputActionState m_State; //Field offset: 0x0
	internal int m_BindingIndex; //Field offset: 0x8

	public IEnumerable<PartBinding> controls
	{
		 get { } //Length: 128
	}

	public float EvaluateMagnitude(int partNumber) { }

	public IEnumerable<PartBinding> get_controls() { }

	public double GetPressTime(int partNumber) { }

	public TComparer ReadValue(int partNumber) { }

	public TValue ReadValue(int partNumber, out InputControl sourceControl) { }

	public TValue ReadValue(int partNumber, TValue comparer = null) { }

	public TValue ReadValue(int partNumber, out InputControl sourceControl, TComparer comparer = null) { }

	public void ReadValue(int partNumber, void* buffer, int bufferSize) { }

	public bool ReadValueAsButton(int partNumber) { }

	public object ReadValueAsObject(int partNumber) { }

}

