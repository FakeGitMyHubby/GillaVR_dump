namespace System.Net.Security;

internal class SecurityBuffer
{
	public int size; //Field offset: 0x10
	public SecurityBufferType type; //Field offset: 0x14
	public byte[] token; //Field offset: 0x18
	public SafeHandle unmanagedToken; //Field offset: 0x20
	public int offset; //Field offset: 0x28

	public SecurityBuffer(byte[] data, SecurityBufferType tokentype) { }

	public SecurityBuffer(int size, SecurityBufferType tokentype) { }

	public SecurityBuffer(ChannelBinding binding) { }

}

