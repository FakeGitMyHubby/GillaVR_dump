namespace System.Net;

[DefaultMember("Item")]
internal sealed class TrackingStringDictionary : StringDictionary
{
	private readonly bool _isReadOnly; //Field offset: 0x18
	private bool _isChanged; //Field offset: 0x19

	internal bool IsChanged
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override string Item
	{
		 get { } //Length: 8
		 set { } //Length: 112
	}

	internal TrackingStringDictionary() { }

	internal TrackingStringDictionary(bool isReadOnly) { }

	public override void Add(string key, string value) { }

	public override void Clear() { }

	internal bool get_IsChanged() { }

	public override string get_Item(string key) { }

	public override void Remove(string key) { }

	internal void set_IsChanged(bool value) { }

	public override void set_Item(string key, string value) { }

}

