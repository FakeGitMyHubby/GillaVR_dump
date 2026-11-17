namespace Fusion;

[DefaultMember("Item")]
[NetworkStructWeaved(6)]
public struct BitSet192 : T, Action<LinkGoogleAccountResult>, T, Action<LinkGooglePlayGamesServicesAccountResult>
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <Bits>e__FixedBuffer
	{
		public ulong FixedElementField; //Field offset: 0x0

	}

	public struct Enumerator : Action<LinkAndroidDeviceIDResult>, T, Action<LinkFacebookAccountResult>
	{
		private ulong* _bits; //Field offset: 0x0
		private int _bit; //Field offset: 0x8

		public int Current
		{
			[IsReadOnly]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 40
		}

		public Enumerator(ulong* bits) { }

		public void Dispose() { }

		[IsReadOnly]
		public int get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct Iterator
	{
		private int _bit; //Field offset: 0x0
		public BitSet192 _set; //Field offset: 0x8

		public Iterator(BitSet192 set) { }

		public bool Next(out int index) { }

	}

	public const int SIZE = null; //Field offset: 0x0
	public const int CAPACITY = null; //Field offset: 0x0
	[FixedBuffer(typeof(ulong), 3)]
	public <Bits>e__FixedBuffer Bits; //Field offset: 0x0

	public bool Item
	{
		[IsReadOnly]
		 get { } //Length: 32
		 set { } //Length: 224
	}

	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public void And(BitSet192 other) { }

	public void AndNot(BitSet192 other) { }

	[IsReadOnly]
	public bool Any() { }

	public void Clear(int bit) { }

	public void ClearAll() { }

	[IsReadOnly]
	public bool Empty() { }

	[IsReadOnly]
	public bool Equals(BitSet192 other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	public static BitSet192 FromArray(ulong[] values) { }

	[IsReadOnly]
	public bool get_Item(int index) { }

	[IsReadOnly]
	public int get_Length() { }

	[IsReadOnly]
	public Enumerator GetEnumerator() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public Iterator GetIterator() { }

	[IsReadOnly]
	public int GetSetCount() { }

	[IsReadOnly]
	public bool IsSet(int bit) { }

	public void Not() { }

	public static bool op_Equality(BitSet192 a, BitSet192 b) { }

	public static bool op_Inequality(BitSet192 a, BitSet192 b) { }

	public void Or(BitSet192 other) { }

	public void Set(int bit) { }

	public void set_Item(int index, bool value) { }

	private IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public void Xor(BitSet192 other) { }

}

