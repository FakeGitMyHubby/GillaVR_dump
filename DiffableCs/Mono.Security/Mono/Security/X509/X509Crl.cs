namespace Mono.Security.X509;

[DefaultMember("Item")]
public class X509Crl
{
	public class DeriveBytes
	{
		public class SignerInfo
		{
			private byte version; //Field offset: 0x10
			private string hashAlgorithm; //Field offset: 0x18
			private ArrayList authenticatedAttributes; //Field offset: 0x20
			private ArrayList unauthenticatedAttributes; //Field offset: 0x28
			private byte[] signature; //Field offset: 0x30
			private string issuer; //Field offset: 0x38
			private byte[] serial; //Field offset: 0x40
			private byte[] ski; //Field offset: 0x48

			public ArrayList AuthenticatedAttributes
			{
				 get { } //Length: 8
			}

			public string HashName
			{
				 get { } //Length: 8
				 set { } //Length: 8
			}

			public string IssuerName
			{
				 get { } //Length: 8
			}

			public byte[] SerialNumber
			{
				 get { } //Length: 116
			}

			public byte[] Signature
			{
				 get { } //Length: 116
			}

			public ArrayList UnauthenticatedAttributes
			{
				 get { } //Length: 8
			}

			public byte Version
			{
				 get { } //Length: 8
			}

			public SignerInfo() { }

			public SignerInfo(ASN1 asn1) { }

			public ArrayList get_AuthenticatedAttributes() { }

			public string get_HashName() { }

			public string get_IssuerName() { }

			public byte[] get_SerialNumber() { }

			public byte[] get_Signature() { }

			public ArrayList get_UnauthenticatedAttributes() { }

			public byte get_Version() { }

			public void set_HashName(string value) { }

		}

		private static byte[] keyDiversifier; //Field offset: 0x0
		private static byte[] ivDiversifier; //Field offset: 0x8
		private static byte[] macDiversifier; //Field offset: 0x10
		private string _hashName; //Field offset: 0x10
		private int _iterations; //Field offset: 0x18
		private byte[] _password; //Field offset: 0x20
		private byte[] _salt; //Field offset: 0x28

		public string HashName
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public int IterationCount
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public byte[] Password
		{
			 get { } //Length: 120
			 set { } //Length: 196
		}

		public byte[] Salt
		{
			 get { } //Length: 120
			 set { } //Length: 188
		}

		private static DeriveBytes() { }

		public DeriveBytes() { }

		private void Adjust(byte[] a, int aOff, byte[] b) { }

		private byte[] Derive(byte[] diversifier, int n) { }

		public byte[] DeriveIV(int size) { }

		public byte[] DeriveKey(int size) { }

		public byte[] DeriveMAC(int size) { }

		public string get_HashName() { }

		public int get_IterationCount() { }

		public byte[] get_Password() { }

		public byte[] get_Salt() { }

		public void set_HashName(string value) { }

		public void set_IterationCount(int value) { }

		public void set_Password(byte[] value) { }

		public void set_Salt(byte[] value) { }

	}

	private string issuer; //Field offset: 0x10
	private byte version; //Field offset: 0x18
	private DateTime thisUpdate; //Field offset: 0x20
	private DateTime nextUpdate; //Field offset: 0x28
	private ArrayList entries; //Field offset: 0x30
	private string signatureOID; //Field offset: 0x38
	private byte[] signature; //Field offset: 0x40
	private X509ExtensionCollection extensions; //Field offset: 0x48
	private byte[] encoded; //Field offset: 0x50
	private byte[] hash_value; //Field offset: 0x58

	public ArrayList Entries
	{
		 get { } //Length: 12
	}

	public X509ExtensionCollection Extensions
	{
		 get { } //Length: 8
	}

	public byte[] Hash
	{
		 get { } //Length: 516
	}

	public bool IsCurrent
	{
		 get { } //Length: 96
	}

	public string IssuerName
	{
		 get { } //Length: 8
	}

	public X509CrlEntry Item
	{
		 get { } //Length: 152
	}

	public X509CrlEntry Item
	{
		 get { } //Length: 4
	}

	public DateTime NextUpdate
	{
		 get { } //Length: 8
	}

	public byte[] RawData
	{
		 get { } //Length: 120
	}

	public byte[] Signature
	{
		 get { } //Length: 116
	}

	public string SignatureAlgorithm
	{
		 get { } //Length: 8
	}

	public DateTime ThisUpdate
	{
		 get { } //Length: 8
	}

	public byte Version
	{
		 get { } //Length: 8
	}

	public X509Crl(byte[] crl) { }

	private bool Compare(byte[] array1, byte[] array2) { }

	public static X509Crl CreateFromFile(string filename) { }

	public ArrayList get_Entries() { }

	public X509ExtensionCollection get_Extensions() { }

	public byte[] get_Hash() { }

	public bool get_IsCurrent() { }

	public string get_IssuerName() { }

	public X509CrlEntry get_Item(int index) { }

	public X509CrlEntry get_Item(byte[] serialNumber) { }

	public DateTime get_NextUpdate() { }

	public byte[] get_RawData() { }

	public byte[] get_Signature() { }

	public string get_SignatureAlgorithm() { }

	public DateTime get_ThisUpdate() { }

	public byte get_Version() { }

	public byte[] GetBytes() { }

	public X509CrlEntry GetCrlEntry(X509Certificate x509) { }

	public X509CrlEntry GetCrlEntry(byte[] serialNumber) { }

	private void Parse(byte[] crl) { }

	public bool VerifySignature(AsymmetricAlgorithm aa) { }

	public bool VerifySignature(X509Certificate x509) { }

	internal bool VerifySignature(DSA dsa) { }

	internal bool VerifySignature(RSA rsa) { }

	public bool WasCurrent(DateTime instant) { }

}

