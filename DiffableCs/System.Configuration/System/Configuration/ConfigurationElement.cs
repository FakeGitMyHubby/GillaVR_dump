namespace System.Configuration;

[DefaultMember("Item")]
public abstract class ConfigurationElement
{

	protected internal virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	protected internal virtual void DeserializeElement(XmlReader reader, bool serializeCollectionKey) { }

	protected internal virtual ConfigurationPropertyCollection get_Properties() { }

	protected internal virtual void InitializeDefault() { }

	protected internal virtual bool IsModified() { }

	protected virtual void PostDeserialize() { }

	protected internal virtual void Reset(ConfigurationElement parentElement) { }

	protected internal virtual void ResetModified() { }

	protected internal virtual bool SerializeToXmlElement(XmlWriter writer, string elementName) { }

	protected internal virtual void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode) { }

}

