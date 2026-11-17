namespace Internal.Cryptography.Pal;

internal struct CertificateData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal string <.cctor>b__10_0(KeyValuePair<string, string> kvp) { }

		internal string <.cctor>b__10_1(KeyValuePair<string, string> kvp) { }

	}

	internal struct AlgorithmIdentifier
	{
		internal string AlgorithmId; //Field offset: 0x0
		internal byte[] Parameters; //Field offset: 0x8

	}

	internal byte[] RawData; //Field offset: 0x0
	internal byte[] SubjectPublicKeyInfo; //Field offset: 0x8
	internal int Version; //Field offset: 0x10
	internal byte[] SerialNumber; //Field offset: 0x18
	internal AlgorithmIdentifier TbsSignature; //Field offset: 0x20
	internal X500DistinguishedName Issuer; //Field offset: 0x30
	internal DateTime NotBefore; //Field offset: 0x38
	internal DateTime NotAfter; //Field offset: 0x40
	internal X500DistinguishedName Subject; //Field offset: 0x48
	internal AlgorithmIdentifier PublicKeyAlgorithm; //Field offset: 0x50
	internal byte[] PublicKey; //Field offset: 0x60
	internal byte[] IssuerUniqueId; //Field offset: 0x68
	internal byte[] SubjectUniqueId; //Field offset: 0x70
	internal List<X509Extension> Extensions; //Field offset: 0x78
	internal AlgorithmIdentifier SignatureAlgorithm; //Field offset: 0x80
	internal byte[] SignatureValue; //Field offset: 0x90

	internal CertificateData(byte[] rawData) { }

	private static string FindAltNameMatch(byte[] extensionBytes, GeneralNameType matchType, string otherOid) { }

	public string GetNameInfo(X509NameType nameType, bool forIssuer) { }

	private static string GetSimpleNameInfo(X500DistinguishedName name) { }

	[IteratorStateMachine(typeof(<ReadReverseRdns>d__21))]
	private static IEnumerable<KeyValuePair<string, string>> ReadReverseRdns(X500DistinguishedName name) { }

}

