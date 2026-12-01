namespace Unity.Collections;

public struct NativeSlice`1 : T, JaggedSpan<InternalMeshLodRendererSettings>, T
{
	public struct ReadOnly : T, Iterator<TSource>
	{
		internal static class BindingsMarshaller
		{

		}

		internal void* m_Buffer; //Field offset: 0x0
		internal int m_Length; //Field offset: 0x0

		public T Item
		{
			 get { } //Length: 80
		}

		public int Length
		{
			 get { } //Length: 8
		}

		internal ReadOnly(void* buffer, int length) { }

		public ReadOnlySpan<T> AsReadOnlySpan() { }

		public T get_Item(int index) { }

		public int get_Length() { }

		public Enumerator<T> GetEnumerator() { }

		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	internal byte* m_Buffer; //Field offset: 0x0
	internal int m_Stride; //Field offset: 0x0
	internal int m_Length; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 88
		 set { } //Length: 96
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public int Stride
	{
		 get { } //Length: 8
	}

	public NativeSlice`1(NativeSlice<T> slice, int start, int length) { }

	public NativeSlice`1(NativeArray<T> array) { }

	public NativeSlice`1(NativeArray<T> array, int start, int length) { }

	public void CopyFrom(NativeSlice<T> slice) { }

	public bool Equals(NativeSlice<T> other) { }

	public override bool Equals(object obj) { }

	public T get_Item(int index) { }

	public int get_Length() { }

	public int get_Stride() { }

	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	public static NativeSlice<T> op_Implicit(NativeArray<T> array) { }

	public void set_Item(int index, T value) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

