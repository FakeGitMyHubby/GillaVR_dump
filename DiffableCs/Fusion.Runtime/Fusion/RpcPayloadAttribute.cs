namespace Fusion;

[AttributeUsage(2048)]
public sealed class RpcPayloadAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly int <ByteCount>k__BackingField; //Field offset: 0x10

	public int ByteCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RpcPayloadAttribute() { }

	public RpcPayloadAttribute(int byteSize) { }

	[CompilerGenerated]
	public int get_ByteCount() { }

}

