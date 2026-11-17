namespace System.Security.Cryptography;

[ComVisible(True)]
public abstract class KeyedHashAlgorithm : HashAlgorithm
{
	protected byte[] KeyValue; //Field offset: 0x28

	public virtual byte[] Key
	{
		 get { } //Length: 120
		 set { } //Length: 260
	}

	protected KeyedHashAlgorithm() { }

	public static KeyedHashAlgorithm Create() { }

	public static KeyedHashAlgorithm Create(string algName) { }

	protected override void Dispose(bool disposing) { }

	public virtual byte[] get_Key() { }

	public virtual void set_Key(byte[] value) { }

}

