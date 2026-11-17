namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAPKCS1SignatureFormatter : AsymmetricSignatureFormatter
{
	private RSA rsa; //Field offset: 0x10
	private string hash; //Field offset: 0x18

	public RSAPKCS1SignatureFormatter() { }

	public RSAPKCS1SignatureFormatter(AsymmetricAlgorithm key) { }

	public override byte[] CreateSignature(byte[] rgbHash) { }

	public override void SetHashAlgorithm(string strName) { }

	public override void SetKey(AsymmetricAlgorithm key) { }

}

