namespace System.Configuration;

public sealed class SettingElementCollection : ConfigurationElementCollection
{

	public override ConfigurationElementCollectionType CollectionType
	{
		 get { } //Length: 56
	}

	protected override string ElementName
	{
		 get { } //Length: 56
	}

	public SettingElementCollection() { }

	public void Add(SettingElement element) { }

	public void Clear() { }

	protected override ConfigurationElement CreateNewElement() { }

	public SettingElement Get(string elementKey) { }

	public override ConfigurationElementCollectionType get_CollectionType() { }

	protected override string get_ElementName() { }

	protected override object GetElementKey(ConfigurationElement element) { }

	public void Remove(SettingElement element) { }

}

