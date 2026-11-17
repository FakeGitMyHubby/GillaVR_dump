namespace Mono.Security;

public sealed class PKCS7
{
	public class ContentInfo
	{
		private string contentType; //Field offset: 0x10
		private ASN1 content; //Field offset: 0x18

		public ASN1 ASN1
		{
			 get { } //Length: 4
		}

		public ASN1 Content
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public string ContentType
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public ContentInfo() { }

		public ContentInfo(string oid) { }

		public ContentInfo(byte[] data) { }

		public ContentInfo(ASN1 asn1) { }

		public ASN1 get_ASN1() { }

		public ASN1 get_Content() { }

		public string get_ContentType() { }

		internal ASN1 GetASN1() { }

		public void set_Content(ASN1 value) { }

		public void set_ContentType(string value) { }

	}

	public class EncryptedData
	{
		private byte _version; //Field offset: 0x10
		private ContentInfo _content; //Field offset: 0x18
		private ContentInfo _encryptionAlgorithm; //Field offset: 0x20
		private byte[] _encrypted; //Field offset: 0x28

		public byte[] EncryptedContent
		{
			 get { } //Length: 116
		}

		public ContentInfo EncryptionAlgorithm
		{
			 get { } //Length: 8
		}

		public EncryptedData() { }

		public EncryptedData(ASN1 asn1) { }

		public byte[] get_EncryptedContent() { }

		public ContentInfo get_EncryptionAlgorithm() { }

	}

	public class SignedData
	{
		private byte version; //Field offset: 0x10
		private string hashAlgorithm; //Field offset: 0x18
		private ContentInfo contentInfo; //Field offset: 0x20
		private X509CertificateCollection certs; //Field offset: 0x28
		private ArrayList crls; //Field offset: 0x30
		private SignerInfo signerInfo; //Field offset: 0x38
		private bool mda; //Field offset: 0x40

		public X509CertificateCollection Certificates
		{
			 get { } //Length: 8
		}

		public ContentInfo ContentInfo
		{
			 get { } //Length: 8
		}

		public string HashName
		{
			 set { } //Length: 60
		}

		public SignerInfo SignerInfo
		{
			 get { } //Length: 8
		}

		public SignedData(ASN1 asn1) { }

		public X509CertificateCollection get_Certificates() { }

		public ContentInfo get_ContentInfo() { }

		public SignerInfo get_SignerInfo() { }

		internal string OidToName(string oid) { }

		public void set_HashName(string value) { }

	}


	public static ASN1 AlgorithmIdentifier(string oid) { }

	public static ASN1 AlgorithmIdentifier(string oid, ASN1 parameters) { }

}

