namespace System.Security.Cryptography;

[ComVisible(True)]
public sealed class DSACryptoServiceProvider : DSA, PassData
{
	private const int PROV_DSS_DH = null; //Field offset: 0x0
	private static bool useMachineKeyStore; //Field offset: 0x0
	private KeyPairPersistence store; //Field offset: 0x20
	private bool persistKey; //Field offset: 0x28
	private bool persisted; //Field offset: 0x29
	private bool privateKeyExportable; //Field offset: 0x2A
	private bool m_disposed; //Field offset: 0x2B
	private DSAManaged dsa; //Field offset: 0x30

	[ComVisible(False)]
	[MonoTODO("call into KeyPairPersistence to get details")]
	public CspKeyContainerInfo CspKeyContainerInfo
	{
		 get { } //Length: 8
	}

	public override string KeyExchangeAlgorithm
	{
		 get { } //Length: 8
	}

	public override int KeySize
	{
		 get { } //Length: 28
	}

	public bool PersistKeyInCsp
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[ComVisible(False)]
	public bool PublicOnly
	{
		 get { } //Length: 24
	}

	public override string SignatureAlgorithm
	{
		 get { } //Length: 64
	}

	public static bool UseMachineKeyStore
	{
		 get { } //Length: 72
		 set { } //Length: 80
	}

	public DSACryptoServiceProvider() { }

	public DSACryptoServiceProvider(CspParameters parameters) { }

	public DSACryptoServiceProvider(int dwKeySize) { }

	public DSACryptoServiceProvider(int dwKeySize, CspParameters parameters) { }

	private void Common(int dwKeySize, bool parameters) { }

	private void Common(CspParameters parameters) { }

	public override byte[] CreateSignature(byte[] rgbHash) { }

	protected override void Dispose(bool disposing) { }

	[ComVisible(False)]
	public byte[] ExportCspBlob(bool includePrivateParameters) { }

	public override DSAParameters ExportParameters(bool includePrivateParameters) { }

	protected override void Finalize() { }

	public CspKeyContainerInfo get_CspKeyContainerInfo() { }

	public override string get_KeyExchangeAlgorithm() { }

	public override int get_KeySize() { }

	public bool get_PersistKeyInCsp() { }

	public bool get_PublicOnly() { }

	public override string get_SignatureAlgorithm() { }

	public static bool get_UseMachineKeyStore() { }

	protected override byte[] HashData(Stream data, HashAlgorithmName hashAlgorithm) { }

	protected override byte[] HashData(byte[] data, int offset, int count, HashAlgorithmName hashAlgorithm) { }

	[ComVisible(False)]
	public void ImportCspBlob(byte[] keyBlob) { }

	public override void ImportParameters(DSAParameters parameters) { }

	private void OnKeyGenerated(object sender, EventArgs e) { }

	public void set_PersistKeyInCsp(bool value) { }

	public static void set_UseMachineKeyStore(bool value) { }

	public byte[] SignData(byte[] buffer, int offset, int count) { }

	public byte[] SignData(byte[] buffer) { }

	public byte[] SignData(Stream inputStream) { }

	public byte[] SignHash(byte[] rgbHash, string str) { }

	public bool VerifyData(byte[] rgbData, byte[] rgbSignature) { }

	public bool VerifyHash(byte[] rgbHash, string str, byte[] rgbSignature) { }

	public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature) { }

}

