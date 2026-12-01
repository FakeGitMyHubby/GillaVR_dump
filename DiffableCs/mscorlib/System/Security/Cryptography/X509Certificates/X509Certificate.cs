namespace System.Security.Cryptography.X509Certificates;

public class X509Certificate : T, IDataReader<T>, T
{
	private X509CertificateImpl impl; //Field offset: 0x10
	private byte[] lazyCertHash; //Field offset: 0x18
	private byte[] lazySerialNumber; //Field offset: 0x20
	private string lazyIssuer; //Field offset: 0x28
	private string lazySubject; //Field offset: 0x30
	private string lazyKeyAlgorithm; //Field offset: 0x38
	private byte[] lazyKeyAlgorithmParameters; //Field offset: 0x40
	private byte[] lazyPublicKey; //Field offset: 0x48
	private DateTime lazyNotBefore; //Field offset: 0x50
	private DateTime lazyNotAfter; //Field offset: 0x58

	internal X509CertificateImpl Impl
	{
		 get { } //Length: 8
	}

	public string Issuer
	{
		 get { } //Length: 100
	}

	internal bool IsValid
	{
		 get { } //Length: 24
	}

	public string Subject
	{
		 get { } //Length: 100
	}

	public X509Certificate() { }

	public X509Certificate(byte[] data) { }

	internal X509Certificate(X509CertificateImpl impl) { }

	public X509Certificate(string fileName) { }

	public X509Certificate(string fileName, string password, X509KeyStorageFlags keyStorageFlags) { }

	public X509Certificate(X509Certificate cert) { }

	public X509Certificate(SerializationInfo info, StreamingContext context) { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	public override bool Equals(object obj) { }

	public virtual bool Equals(X509Certificate other) { }

	protected static string FormatDate(DateTime date) { }

	internal X509CertificateImpl get_Impl() { }

	public string get_Issuer() { }

	internal bool get_IsValid() { }

	public string get_Subject() { }

	public virtual byte[] GetCertHash() { }

	public virtual string GetCertHashString() { }

	public override int GetHashCode() { }

	public virtual string GetKeyAlgorithm() { }

	public virtual byte[] GetKeyAlgorithmParameters() { }

	internal DateTime GetNotAfter() { }

	internal DateTime GetNotBefore() { }

	public virtual byte[] GetPublicKey() { }

	public virtual byte[] GetRawCertData() { }

	private byte[] GetRawCertHash() { }

	private byte[] GetRawSerialNumber() { }

	public virtual byte[] GetSerialNumber() { }

	public virtual string GetSerialNumberString() { }

	internal void ImportHandle(X509CertificateImpl impl) { }

	public virtual void Reset() { }

	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal void ThrowIfInvalid() { }

	public override string ToString() { }

	public virtual string ToString(bool fVerbose) { }

	internal static void ValidateKeyStorageFlags(X509KeyStorageFlags keyStorageFlags) { }

}

