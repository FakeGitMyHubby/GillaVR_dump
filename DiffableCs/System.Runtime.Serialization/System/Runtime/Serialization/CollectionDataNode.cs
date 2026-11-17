namespace System.Runtime.Serialization;

internal class CollectionDataNode
{
	private IList<IDataNode> items; //Field offset: 0x50
	private string itemName; //Field offset: 0x58
	private string itemNamespace; //Field offset: 0x60
	private int size; //Field offset: 0x68

	internal string ItemName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string ItemNamespace
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal IList<IDataNode> Items
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal int Size
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal CollectionDataNode() { }

	public override void Clear() { }

	internal string get_ItemName() { }

	internal string get_ItemNamespace() { }

	internal IList<IDataNode> get_Items() { }

	internal int get_Size() { }

	public override void GetData(ElementData element) { }

	internal void set_ItemName(string value) { }

	internal void set_ItemNamespace(string value) { }

	internal void set_Items(IList<IDataNode> value) { }

	internal void set_Size(int value) { }

}

