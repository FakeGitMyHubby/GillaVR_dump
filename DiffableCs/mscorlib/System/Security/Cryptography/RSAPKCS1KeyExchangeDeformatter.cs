namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAPKCS1KeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter
{
	private RSA _rsaKey; //Field offset: 0x10
	private Nullable<bool> _rsaOverridesDecrypt; //Field offset: 0x18
	private RandomNumberGenerator RngValue; //Field offset: 0x20

	private bool OverridesDecrypt
	{
		 get { } //Length: 504
	}

	public override string Parameters
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public RandomNumberGenerator RNG
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RSAPKCS1KeyExchangeDeformatter() { }

	public RSAPKCS1KeyExchangeDeformatter(AsymmetricAlgorithm key) { }

	public override byte[] DecryptKeyExchange(byte[] rgbIn) { }

	private bool get_OverridesDecrypt() { }

	public override string get_Parameters() { }

	public RandomNumberGenerator get_RNG() { }

	public override void set_Parameters(string value) { }

	public void set_RNG(RandomNumberGenerator value) { }

	public override void SetKey(AsymmetricAlgorithm key) { }

}

