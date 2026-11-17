namespace Mono.Security.X509;

public class X509Stores
{
	public class X509CertificateEnumerator : IEnumerator<LckCaptureError>
	{
		private IEnumerator enumerator; //Field offset: 0x10

		public X509Certificate Current
		{
			 get { } //Length: 240
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 164
		}

		public X509CertificateEnumerator(X509CertificateCollection mappings) { }

		public X509Certificate get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private bool System.Collections.IEnumerator.MoveNext() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	private string _storePath; //Field offset: 0x10
	private bool _newFormat; //Field offset: 0x18
	private X509Store _personal; //Field offset: 0x20
	private X509Store _other; //Field offset: 0x28
	private X509Store _intermediate; //Field offset: 0x30
	private X509Store _trusted; //Field offset: 0x38
	private X509Store _untrusted; //Field offset: 0x40

	public X509Store IntermediateCA
	{
		 get { } //Length: 240
	}

	public X509Store OtherPeople
	{
		 get { } //Length: 220
	}

	public X509Store Personal
	{
		 get { } //Length: 220
	}

	public X509Store TrustedRoot
	{
		 get { } //Length: 240
	}

	public X509Store Untrusted
	{
		 get { } //Length: 236
	}

	internal X509Stores(string path, bool newFormat) { }

	public void Clear() { }

	public X509Store get_IntermediateCA() { }

	public X509Store get_OtherPeople() { }

	public X509Store get_Personal() { }

	public X509Store get_TrustedRoot() { }

	public X509Store get_Untrusted() { }

	public X509Store Open(string storeName, bool create) { }

}

