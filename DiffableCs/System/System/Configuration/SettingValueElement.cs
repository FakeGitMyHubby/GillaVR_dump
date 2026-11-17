namespace System.Configuration;

public sealed class SettingValueElement : ConfigurationElement
{

	protected override ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public XmlNode ValueXml
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public SettingValueElement() { }

	protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey) { }

	protected override ConfigurationPropertyCollection get_Properties() { }

	public XmlNode get_ValueXml() { }

	protected override bool IsModified() { }

	protected override void Reset(ConfigurationElement parentElement) { }

	protected override void ResetModified() { }

	protected override bool SerializeToXmlElement(XmlWriter writer, string elementName) { }

	public void set_ValueXml(XmlNode value) { }

	protected override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode) { }

}

