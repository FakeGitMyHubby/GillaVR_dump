namespace Mono.Security.X509;

public class X509CertificateCollection : CollectionBase, PlayFabRequestEvent<ConsumePS5EntitlementsRequest>
{
	public class X509CrlEntry
	{
		private byte[] sn; //Field offset: 0x10
		private DateTime revocationDate; //Field offset: 0x18
		private X509ExtensionCollection extensions; //Field offset: 0x20

		public X509ExtensionCollection Extensions
		{
			 get { } //Length: 8
		}

		public DateTime RevocationDate
		{
			 get { } //Length: 8
		}

		public byte[] SerialNumber
		{
			 get { } //Length: 120
		}

		internal X509CrlEntry(byte[] serialNumber, DateTime revocationDate, X509ExtensionCollection extensions) { }

		internal X509CrlEntry(ASN1 entry) { }

		public X509ExtensionCollection get_Extensions() { }

		public DateTime get_RevocationDate() { }

		public byte[] get_SerialNumber() { }

		public byte[] GetBytes() { }

	}


	public X509Certificate Item
	{
		 get { } //Length: 152
		 set { } //Length: 32
	}

	public X509CertificateCollection() { }

	public X509CertificateCollection(X509Certificate[] value) { }

	public X509CertificateCollection(X509CertificateCollection value) { }

	public int Add(X509Certificate value) { }

	public void AddRange(X509CertificateCollection value) { }

	public void AddRange(X509Certificate[] value) { }

	private bool Compare(byte[] array1, byte[] array2) { }

	public bool Contains(X509Certificate value) { }

	public void CopyTo(X509Certificate[] array, int index) { }

	public X509Certificate get_Item(int index) { }

	public X509CertificateEnumerator GetEnumerator() { }

	public override int GetHashCode() { }

	public int IndexOf(X509Certificate value) { }

	public void Insert(int index, X509Certificate value) { }

	public void Remove(X509Certificate value) { }

	public void set_Item(int index, X509Certificate value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

