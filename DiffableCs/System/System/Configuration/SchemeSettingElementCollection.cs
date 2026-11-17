namespace System.Configuration;

[ConfigurationCollection(typeof(SchemeSettingElement), CollectionType = 1, AddItemName = "add", ClearItemsName = "clear", RemoveItemName = "remove")]
[DefaultMember("Item")]
public sealed class SchemeSettingElementCollection : ConfigurationElementCollection
{

	public override ConfigurationElementCollectionType CollectionType
	{
		 get { } //Length: 56
	}

	public SchemeSettingElement Item
	{
		 get { } //Length: 56
	}

	public SchemeSettingElementCollection() { }

	protected override ConfigurationElement CreateNewElement() { }

	public override ConfigurationElementCollectionType get_CollectionType() { }

	public SchemeSettingElement get_Item(int index) { }

	public SchemeSettingElement get_Item(string name) { }

	protected override object GetElementKey(ConfigurationElement element) { }

	public int IndexOf(SchemeSettingElement element) { }

}

