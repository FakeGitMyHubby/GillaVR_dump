namespace Mono.Security.X509;

public class PKCS12 : IEnumerator<KeyCode>
{
	public enum Purpose : int
	{
		Key = null,
		IV = null,
		MAC = null,
	}

	public const string pbeWithSHAAnd128BitRC4 = null; //Field offset: 0x0
	private const int recommendedIterationCount = null; //Field offset: 0x0
	public const string x509Crl = null; //Field offset: 0x0
	public const int CryptoApiPasswordLimit = null; //Field offset: 0x0
	public const string x509Certificate = null; //Field offset: 0x0
	public const string safeContentsBag = null; //Field offset: 0x0
	public const string secretBag = null; //Field offset: 0x0
	public const string crlBag = null; //Field offset: 0x0
	public const string sdsiCertificate = null; //Field offset: 0x0
	public const string pkcs8ShroudedKeyBag = null; //Field offset: 0x0
	public const string certBag = null; //Field offset: 0x0
	public const string pbeWithSHAAnd40BitRC4 = null; //Field offset: 0x0
	public const string pbeWithSHAAnd3KeyTripleDESCBC = null; //Field offset: 0x0
	private static int password_max_length; //Field offset: 0x0
	public const string pbeWithSHAAnd128BitRC2CBC = null; //Field offset: 0x0
	public const string pbeWithSHAAnd40BitRC2CBC = null; //Field offset: 0x0
	public const string keyBag = null; //Field offset: 0x0
	public const string pbeWithSHAAnd2KeyTripleDESCBC = null; //Field offset: 0x0
	private byte[] _password; //Field offset: 0x10
	private ArrayList _keyBags; //Field offset: 0x18
	private ArrayList _secretBags; //Field offset: 0x20
	private X509CertificateCollection _certs; //Field offset: 0x28
	private bool _keyBagsChanged; //Field offset: 0x30
	private bool _secretBagsChanged; //Field offset: 0x31
	private bool _certsChanged; //Field offset: 0x32
	private int _iterations; //Field offset: 0x34
	private ArrayList _safeBags; //Field offset: 0x38
	private RandomNumberGenerator _rng; //Field offset: 0x40

	public X509CertificateCollection Certificates
	{
		 get { } //Length: 1080
	}

	public int IterationCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ArrayList Keys
	{
		 get { } //Length: 1764
	}

	public static int MaximumPasswordLength
	{
		 get { } //Length: 88
		 set { } //Length: 272
	}

	public string Password
	{
		 set { } //Length: 496
	}

	internal RandomNumberGenerator RNG
	{
		 get { } //Length: 48
	}

	public ArrayList Secrets
	{
		 get { } //Length: 928
	}

	private static PKCS12() { }

	public PKCS12(byte[] data, byte[] password) { }

	public PKCS12() { }

	public PKCS12(byte[] data) { }

	public PKCS12(byte[] data, string password) { }

	public void AddCertificate(X509Certificate cert, IDictionary attributes) { }

	public void AddCertificate(X509Certificate cert) { }

	public void AddKeyBag(AsymmetricAlgorithm aa, IDictionary attributes) { }

	public void AddKeyBag(AsymmetricAlgorithm aa) { }

	public void AddPkcs8ShroudedKeyBag(AsymmetricAlgorithm aa) { }

	public void AddPkcs8ShroudedKeyBag(AsymmetricAlgorithm aa, IDictionary attributes) { }

	private void AddPrivateKey(PrivateKeyInfo pki) { }

	public void AddSecretBag(byte[] secret, IDictionary attributes) { }

	public void AddSecretBag(byte[] secret) { }

	private ASN1 CertificateSafeBag(X509Certificate x509, IDictionary attributes) { }

	public object Clone() { }

	private bool Compare(byte[] expected, byte[] actual) { }

	private bool CompareAsymmetricAlgorithm(AsymmetricAlgorithm a1, AsymmetricAlgorithm a2) { }

	private void Decode(byte[] data) { }

	public byte[] Decrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] encryptedData) { }

	public byte[] Decrypt(EncryptedData ed) { }

	public byte[] Encrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] data) { }

	private ContentInfo EncryptedContentInfo(ASN1 safeBags, string algorithmOid) { }

	protected override void Finalize() { }

	public X509CertificateCollection get_Certificates() { }

	public int get_IterationCount() { }

	public ArrayList get_Keys() { }

	public static int get_MaximumPasswordLength() { }

	internal RandomNumberGenerator get_RNG() { }

	public ArrayList get_Secrets() { }

	public AsymmetricAlgorithm GetAsymmetricAlgorithm(IDictionary attrs) { }

	public IDictionary GetAttributes(X509Certificate cert) { }

	public IDictionary GetAttributes(AsymmetricAlgorithm aa) { }

	public byte[] GetBytes() { }

	public X509Certificate GetCertificate(IDictionary attrs) { }

	private DSAParameters GetExistingParameters(out bool found) { }

	public byte[] GetSecret(IDictionary attrs) { }

	private SymmetricAlgorithm GetSymmetricAlgorithm(string algorithmOid, byte[] salt, int iterationCount) { }

	private ASN1 KeyBagSafeBag(AsymmetricAlgorithm aa, IDictionary attributes) { }

	private static byte[] LoadFile(string filename) { }

	public static PKCS12 LoadFromFile(string filename, string password) { }

	public static PKCS12 LoadFromFile(string filename) { }

	private byte[] MAC(byte[] password, byte[] salt, int iterations, byte[] data) { }

	private ASN1 Pkcs8ShroudedKeyBagSafeBag(AsymmetricAlgorithm aa, IDictionary attributes) { }

	private void ReadSafeBag(ASN1 safeBag) { }

	public void RemoveCertificate(X509Certificate cert, IDictionary attrs) { }

	public void RemoveCertificate(X509Certificate cert) { }

	public void RemoveKeyBag(AsymmetricAlgorithm aa) { }

	public void RemovePkcs8ShroudedKeyBag(AsymmetricAlgorithm aa) { }

	public void RemoveSecretBag(byte[] secret) { }

	public void SaveToFile(string filename) { }

	private ASN1 SecretBagSafeBag(byte[] secret, IDictionary attributes) { }

	public void set_IterationCount(int value) { }

	public static void set_MaximumPasswordLength(int value) { }

	public void set_Password(string value) { }

}

