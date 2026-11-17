namespace UnityEngine.InputSystem.LowLevel;

[DefaultMember("Item")]
public struct IMECompositionString : <>c__3<T>, T
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <stateData>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	internal struct Enumerator : T, <>c__2<T>, T
	{
		private IMECompositionString m_CompositionString; //Field offset: 0x0
		private char m_CurrentCharacter; //Field offset: 0x84
		private int m_CurrentIndex; //Field offset: 0x88

		public char Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 40
		}

		public Enumerator(IMECompositionString compositionString) { }

		public void Dispose() { }

		public char get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private int size; //Field offset: 0x0
	[FixedBuffer(typeof(char), 64)]
	private <buffer>e__FixedBuffer buffer; //Field offset: 0x4

	public int Count
	{
		 get { } //Length: 8
	}

	public char Item
	{
		 get { } //Length: 104
	}

	public IMECompositionString(string characters) { }

	public int get_Count() { }

	public char get_Item(int index) { }

	public IEnumerator<char> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override string ToString() { }

}

