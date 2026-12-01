namespace Fusion;

public struct NetworkArray`1 : IReadOnlyCollection<T>, T, IReadOnlyCollection<TValue>
{
	private sealed class <>c__DisplayClass0_0
	{
		public NetworkArray<T> array; //Field offset: 0x0

		public <>c__DisplayClass0_0() { }

		internal T[] <.ctor>b__0() { }

	}

	public struct Enumerator : T, IReadOnlyCollection<TKey>, T
	{
		private int _index; //Field offset: 0x0
		private NetworkArray<T> _array; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 144
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 120
		}

		public Enumerator(NetworkArray<T> array) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private static StringBuilder _stringBuilderCached; //Field offset: 0x0
	private byte* _array; //Field offset: 0x0
	private int _length; //Field offset: 0x0
	private IElementReaderWriter<T> _readerWriter; //Field offset: 0x0

	private object Fusion.INetworkArray.Item
	{
		 get { } //Length: 136
		 set { } //Length: 184
	}

	public T Item
	{
		 get { } //Length: 244
		 set { } //Length: 264
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public NetworkArray`1(byte* array, int length, IElementReaderWriter<T> readerWriter) { }

	public void Clear() { }

	public void CopyFrom(List<T> source, int sourceOffset, int sourceCount) { }

	public void CopyFrom(T[] source, int sourceOffset, int sourceCount) { }

	public void CopyTo(T[] array, bool throwIfOverflow = null) { }

	public void CopyTo(List<T> list) { }

	public void CopyTo(NetworkArray<T> array) { }

	private object Fusion.INetworkArray.get_Item(int index) { }

	private void Fusion.INetworkArray.set_Item(int index, object value) { }

	public T Get(int index) { }

	public T get_Item(int index) { }

	public int get_Length() { }

	public Enumerator<T> GetEnumerator() { }

	internal T GetRef(int index) { }

	public static NetworkArrayReadOnly<T> op_Implicit(NetworkArray<T> value) { }

	public T Set(int index, T value) { }

	public void set_Item(int index, T value) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public T[] ToArray() { }

	private string ToListString() { }

	public NetworkArrayReadOnly<T> ToReadOnly() { }

	public override string ToString() { }

}

