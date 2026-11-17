namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAPKCS1SignatureDeformatter : AsymmetricSignatureDeformatter
{
	private RSA rsa; //Field offset: 0x10
	private string hashName; //Field offset: 0x18

	public RSAPKCS1SignatureDeformatter() { }

	public RSAPKCS1SignatureDeformatter(AsymmetricAlgorithm key) { }

	public override void SetHashAlgorithm(string strName) { }

	public override void SetKey(AsymmetricAlgorithm key) { }

	public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature) { }

}

