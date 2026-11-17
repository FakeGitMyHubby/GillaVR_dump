namespace UnityEngine.UIElements.Unmanaged;

internal struct UnmanagedTempList`1 : T
{
	private NativeArray<T> m_NativeArray; //Field offset: 0x0
	private int m_Count; //Field offset: 0x0

	public ReadOnlySpan<T> Span
	{
		 get { } //Length: 164
	}

	public UnmanagedTempList`1(int capacity) { }

	public void Add(T item) { }

	public void Dispose() { }

	public ReadOnlySpan<T> get_Span() { }

}

