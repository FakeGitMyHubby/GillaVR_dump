namespace Photon.Client;

[DefaultMember("Item")]
public class PhotonHashtable
{
	private static readonly object[] boxedByte; //Field offset: 0x0

	public object Item
	{
		 get { } //Length: 104
		 set { } //Length: 96
	}

	public object Item
	{
		 get { } //Length: 180
		 set { } //Length: 172
	}

	public object Item
	{
		 get { } //Length: 132
		 set { } //Length: 132
	}

	private static PhotonHashtable() { }

	public PhotonHashtable() { }

	public PhotonHashtable(int x) { }

	public void Add(int k, object v) { }

	public void Add(byte k, object v) { }

	public object Clone() { }

	public bool ContainsKey(byte key) { }

	public object get_Item(int key) { }

	public object get_Item(byte key) { }

	public object get_Item(object key) { }

	public static object GetBoxedByte(byte value) { }

	public DictionaryEntryEnumerator GetEnumerator() { }

	public void Remove(byte k) { }

	public void Remove(int k) { }

	public void set_Item(int key, object value) { }

	public void set_Item(object key, object value) { }

	public void set_Item(byte key, object value) { }

	public override string ToString() { }

}

