namespace Fusion;

public sealed class RpcPayloadAttribute : Attribute
{
	private readonly int <ByteCount>k__BackingField; //Field offset: 0x10

	public int ByteCount
	{
		 get { } //Length: 8
	}

	public RpcPayloadAttribute() { }

	public RpcPayloadAttribute(int byteSize) { }

	public int get_ByteCount() { }

}

