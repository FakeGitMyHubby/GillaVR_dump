namespace System.Security.Cryptography.X509Certificates;

public sealed class X509ExtensionCollection : IEqualityComparer<IDebugDisplaySettingsData>, T
{
	private static byte[] Empty; //Field offset: 0x0
	private ArrayList _list; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 32
	}

	public bool IsSynchronized
	{
		 get { } //Length: 32
	}

	public X509Extension Item
	{
		 get { } //Length: 896
	}

	public object SyncRoot
	{
		 get { } //Length: 4
	}

	private static X509ExtensionCollection() { }

	public X509ExtensionCollection() { }

	public int Add(X509Extension extension) { }

	public int get_Count() { }

	public bool get_IsSynchronized() { }

	public X509Extension get_Item(string oid) { }

	public object get_SyncRoot() { }

	public X509ExtensionEnumerator GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

