namespace System.Security.Cryptography.X509Certificates;

[DefaultMember("Item")]
public class X509CertificateCollection : CollectionBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Encoding> <>9__45_0; //Field offset: 0x8
		public static Func<Encoding> <>9__45_1; //Field offset: 0x10
		public static Func<DateTimeFormatInfo> <>9__51_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal Encoding <ReadT61String>b__45_0() { }

		internal Encoding <ReadT61String>b__45_1() { }

		internal DateTimeFormatInfo <ReadTime>b__51_0() { }

	}


	public X509Certificate Item
	{
		 get { } //Length: 152
	}

	public X509CertificateCollection() { }

	public X509CertificateCollection(X509CertificateCollection value) { }

	public void AddRange(X509CertificateCollection value) { }

	public X509Certificate get_Item(int index) { }

	public X509CertificateEnumerator GetEnumerator() { }

	public override int GetHashCode() { }

}

