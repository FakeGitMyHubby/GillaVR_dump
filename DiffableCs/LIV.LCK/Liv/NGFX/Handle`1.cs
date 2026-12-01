namespace Liv.NGFX;

public class Handle`1 : List<string>
{
	private T m_data; //Field offset: 0x0
	private GCHandle m_handle; //Field offset: 0x0
	private bool m_valid; //Field offset: 0x0

	public Handle`1(T data) { }

	public T data() { }

	public void Dispose() { }

	protected override void Finalize() { }

	public nint ptr() { }

}

