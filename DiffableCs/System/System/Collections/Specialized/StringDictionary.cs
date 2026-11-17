namespace System.Collections.Specialized;

[DefaultMember("Item")]
public class StringDictionary : T
{
	internal Hashtable contents; //Field offset: 0x10

	public virtual string Item
	{
		 get { } //Length: 168
		 set { } //Length: 148
	}

	public StringDictionary() { }

	public virtual void Add(string key, string value) { }

	public virtual void Clear() { }

	public virtual string get_Item(string key) { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual void Remove(string key) { }

	public virtual void set_Item(string key, string value) { }

}

