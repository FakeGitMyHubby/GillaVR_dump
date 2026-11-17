namespace Unity.Collections;

[DebuggerDisplay("Length = {Length}")]
[DebuggerTypeProxy(typeof(NativeSliceDebugView`1))]
[DefaultMember("Item")]
[NativeContainer]
[NativeContainerSupportsMinMaxWriteRestriction]
public struct NativeSlice`1 : Action<ScriptableRenderContext, List<Camera>>, T, Action<Vector3, float>
{
	[DebuggerDisplay("Length = {Length}")]
	[DebuggerTypeProxy(typeof(NativeArrayReadOnlyDebugView`1))]
	[DefaultMember("Item")]
	[NativeContainer]
	[NativeContainerIsReadOnly]
	public struct ReadOnly : Action<LckResult, EchoDisableReason>, T
	{
		internal static class BindingsMarshaller
		{

		}

		[NativeDisableUnsafePtrRestriction]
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

		[IsReadOnly]
		public ReadOnlySpan<T> AsReadOnlySpan() { }

		public T get_Item(int index) { }

		public int get_Length() { }

		public Enumerator<T> GetEnumerator() { }

		private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[NativeDisableUnsafePtrRestriction]
	internal byte* m_Buffer; //Field offset: 0x0
	internal int m_Stride; //Field offset: 0x0
	internal int m_Length; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 88
		[WriteAccessRequired]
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

	[WriteAccessRequired]
	public void CopyFrom(NativeSlice<T> slice) { }

	public bool Equals(NativeSlice<T> other) { }

	public override bool Equals(object obj) { }

	public T get_Item(int index) { }

	public int get_Length() { }

	public int get_Stride() { }

	public Enumerator<T> GetEnumerator() { }

	public override int GetHashCode() { }

	public static NativeSlice<T> op_Implicit(NativeArray<T> array) { }

	[WriteAccessRequired]
	public void set_Item(int index, T value) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

