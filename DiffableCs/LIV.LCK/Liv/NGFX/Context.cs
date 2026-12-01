namespace Liv.NGFX;

public class Context : List<string>
{
	private nint m_context; //Field offset: 0x10
	private bool m_valid; //Field offset: 0x18

	public nint ptr
	{
		 get { } //Length: 8
	}

	public bool valid
	{
		 get { } //Length: 8
	}

	public Context() { }

	public void Dispose() { }

	protected override void Finalize() { }

	public nint get_ptr() { }

	public bool get_valid() { }

	public static nint op_Implicit(Context c) { }

}

