namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAOAEPKeyExchangeFormatter : AsymmetricKeyExchangeFormatter
{
	private byte[] ParameterValue; //Field offset: 0x10
	private RSA _rsaKey; //Field offset: 0x18
	private Nullable<bool> _rsaOverridesEncrypt; //Field offset: 0x20
	private RandomNumberGenerator RngValue; //Field offset: 0x28

	private bool OverridesEncrypt
	{
		 get { } //Length: 504
	}

	public byte[] Parameter
	{
		 get { } //Length: 116
		 set { } //Length: 188
	}

	public override string Parameters
	{
		 get { } //Length: 8
	}

	public RandomNumberGenerator Rng
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RSAOAEPKeyExchangeFormatter() { }

	public RSAOAEPKeyExchangeFormatter(AsymmetricAlgorithm key) { }

	public override byte[] CreateKeyExchange(byte[] rgbData) { }

	public override byte[] CreateKeyExchange(byte[] rgbData, Type symAlgType) { }

	private bool get_OverridesEncrypt() { }

	public byte[] get_Parameter() { }

	public override string get_Parameters() { }

	public RandomNumberGenerator get_Rng() { }

	public void set_Parameter(byte[] value) { }

	public void set_Rng(RandomNumberGenerator value) { }

	public override void SetKey(AsymmetricAlgorithm key) { }

}

