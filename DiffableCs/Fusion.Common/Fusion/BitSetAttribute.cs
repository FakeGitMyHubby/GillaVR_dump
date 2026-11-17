namespace Fusion;

[AttributeUsage(256, AllowMultiple = False)]
public sealed class BitSetAttribute : DrawerPropertyAttribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly int <BitCount>k__BackingField; //Field offset: 0x18

	public int BitCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BitSetAttribute(int bitCount) { }

	[CompilerGenerated]
	public int get_BitCount() { }

}

