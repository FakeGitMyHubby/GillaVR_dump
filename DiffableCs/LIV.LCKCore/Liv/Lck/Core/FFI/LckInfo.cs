namespace Liv.Lck.Core.FFI;

internal struct LckInfo
{
	public nint Version; //Field offset: 0x0
	public int BuildNumber; //Field offset: 0x8

	private LckInfo(LckInfo lckInfo) { }

	public static LckInfo AllocateFromLckInfo(LckInfo lckInfo) { }

	public void Free() { }

}

