namespace System.Security;

[MonoTODO("work in progress - encryption is missing")]
public sealed class SecureString : T
{
	private int length; //Field offset: 0x10
	private bool disposed; //Field offset: 0x14
	private byte[] data; //Field offset: 0x18

	public int Length
	{
		 get { } //Length: 92
	}

	public SecureString() { }

	[CLSCompliant(False)]
	public SecureString(char* value, int length) { }

	private void Alloc(int length, bool realloc) { }

	public SecureString Copy() { }

	private void Decrypt() { }

	public void Dispose() { }

	private void Encrypt() { }

	public int get_Length() { }

	internal byte[] GetBuffer() { }

}

