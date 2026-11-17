namespace Fusion;

[DefaultMember("Item")]
[NetworkStructWeaved(2)]
public struct BitSet64 : T, Action<LckAvailableCosmeticInfo>, T, Action<LckDiContainer>
{
	public struct Enumerator : Action<JoinMatchmakingTicketResult>, T, Action<LckAvailableCosmeticInfo>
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
		public BitSet64 _set; //Field offset: 0x8

		public Iterator(BitSet64 set) { }

		public bool Next(out int index) { }

	}

	internal struct NameDeferred
	{
		private Behaviour _behaviour; //Field offset: 0x0

		public NameDeferred(Behaviour behaviour) { }

		public static NameDeferred op_Explicit(Behaviour behaviour) { }

		public static string op_Implicit(NameDeferred wrapper) { }

		[IsReadOnly]
		public override string ToString() { }

	}

	public const int SIZE = null; //Field offset: 0x0
	public const int CAPACITY = null; //Field offset: 0x0
	[FixedBuffer(typeof(ulong), 1)]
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

	public void And(BitSet64 other) { }

	public void AndNot(BitSet64 other) { }

	[IsReadOnly]
	public bool Any() { }

	public void Clear(int bit) { }

	public void ClearAll() { }

	[IsReadOnly]
	public bool Empty() { }

	[IsReadOnly]
	public bool Equals(BitSet64 other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	public static BitSet64 FromArray(ulong[] values) { }

	public static BitSet64 FromValue(ulong value) { }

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

	public static bool op_Equality(BitSet64 a, BitSet64 b) { }

	public static bool op_Inequality(BitSet64 a, BitSet64 b) { }

	public void Or(BitSet64 other) { }

	public void Set(int bit) { }

	public void set_Item(int index, bool value) { }

	private IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public void Xor(BitSet64 other) { }

}

