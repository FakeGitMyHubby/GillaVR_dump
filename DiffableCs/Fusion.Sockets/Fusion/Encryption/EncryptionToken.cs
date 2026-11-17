namespace Fusion.Encryption;

internal class EncryptionToken
{
	public byte[] Key; //Field offset: 0x10
	public byte[] KeyEncrypted; //Field offset: 0x18

	public EncryptionToken() { }

	public override string ToString() { }

}

