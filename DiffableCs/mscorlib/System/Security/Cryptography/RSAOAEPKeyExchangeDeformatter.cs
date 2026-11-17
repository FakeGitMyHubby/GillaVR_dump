namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAOAEPKeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter
{
	private RSA _rsaKey; //Field offset: 0x10
	private Nullable<bool> _rsaOverridesDecrypt; //Field offset: 0x18

	private bool OverridesDecrypt
	{
		 get { } //Length: 504
	}

	public override string Parameters
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public RSAOAEPKeyExchangeDeformatter() { }

	public RSAOAEPKeyExchangeDeformatter(AsymmetricAlgorithm key) { }

	public override byte[] DecryptKeyExchange(byte[] rgbData) { }

	private bool get_OverridesDecrypt() { }

	public override string get_Parameters() { }

	public override void set_Parameters(string value) { }

	public override void SetKey(AsymmetricAlgorithm key) { }

}

