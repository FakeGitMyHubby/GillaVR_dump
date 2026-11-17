namespace Mono.Security.X509;

public abstract class X509Builder
{
	private const string defaultHash = null; //Field offset: 0x0
	private string hashName; //Field offset: 0x10

	public string Hash
	{
		 get { } //Length: 8
		 set { } //Length: 100
	}

	protected X509Builder() { }

	private byte[] Build(ASN1 tbs, string hashoid, byte[] signature) { }

	public string get_Hash() { }

	protected string GetOid(string hashName) { }

	public void set_Hash(string value) { }

	public virtual byte[] Sign(AsymmetricAlgorithm aa) { }

	public virtual byte[] Sign(RSA key) { }

	public virtual byte[] Sign(DSA key) { }

	protected abstract ASN1 ToBeSigned(string hashName) { }

}

