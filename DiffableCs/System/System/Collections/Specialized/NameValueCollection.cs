namespace System.Collections.Specialized;

[DefaultMember("Item")]
public class NameValueCollection : NameObjectCollectionBase
{
	private string[] _all; //Field offset: 0x58
	private string[] _allKeys; //Field offset: 0x60

	public virtual string[] AllKeys
	{
		 get { } //Length: 68
	}

	public string Item
	{
		 get { } //Length: 16
	}

	public string Item
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	public NameValueCollection() { }

	protected NameValueCollection(SerializationInfo info, StreamingContext context) { }

	internal NameValueCollection(DBNull dummy) { }

	public NameValueCollection(int capacity) { }

	public NameValueCollection(int capacity, IEqualityComparer equalityComparer) { }

	public void Add(NameValueCollection c) { }

	public virtual void Add(string name, string value) { }

	public virtual void Clear() { }

	public virtual string Get(string name) { }

	public virtual string Get(int index) { }

	public virtual string[] get_AllKeys() { }

	public string get_Item(int index) { }

	public string get_Item(string name) { }

	private static string GetAsOneString(ArrayList list) { }

	private static string[] GetAsStringArray(ArrayList list) { }

	public virtual string GetKey(int index) { }

	public virtual string[] GetValues(int index) { }

	public virtual string[] GetValues(string name) { }

	public bool HasKeys() { }

	internal virtual bool InternalHasKeys() { }

	protected void InvalidateCachedArrays() { }

	public virtual void Remove(string name) { }

	public virtual void Set(string name, string value) { }

	public void set_Item(string name, string value) { }

}

