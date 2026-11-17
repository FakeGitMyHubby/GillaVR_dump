namespace System.Configuration;

public class SettingsProperty
{

	public virtual SettingsAttributeDictionary Attributes
	{
		 get { } //Length: 56
	}

	public virtual object DefaultValue
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public virtual bool IsReadOnly
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public virtual string Name
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public virtual Type PropertyType
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public virtual SettingsProvider Provider
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public virtual SettingsSerializeAs SerializeAs
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool ThrowOnErrorDeserializing
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool ThrowOnErrorSerializing
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public SettingsProperty(SettingsProperty propertyToCopy) { }

	public SettingsProperty(string name) { }

	public SettingsProperty(string name, Type propertyType, SettingsProvider provider, bool isReadOnly, object defaultValue, SettingsSerializeAs serializeAs, SettingsAttributeDictionary attributes, bool throwOnErrorDeserializing, bool throwOnErrorSerializing) { }

	public virtual SettingsAttributeDictionary get_Attributes() { }

	public virtual object get_DefaultValue() { }

	public virtual bool get_IsReadOnly() { }

	public virtual string get_Name() { }

	public virtual Type get_PropertyType() { }

	public virtual SettingsProvider get_Provider() { }

	public virtual SettingsSerializeAs get_SerializeAs() { }

	public bool get_ThrowOnErrorDeserializing() { }

	public bool get_ThrowOnErrorSerializing() { }

	public virtual void set_DefaultValue(object value) { }

	public virtual void set_IsReadOnly(bool value) { }

	public virtual void set_Name(string value) { }

	public virtual void set_PropertyType(Type value) { }

	public virtual void set_Provider(SettingsProvider value) { }

	public virtual void set_SerializeAs(SettingsSerializeAs value) { }

	public void set_ThrowOnErrorDeserializing(bool value) { }

	public void set_ThrowOnErrorSerializing(bool value) { }

}

