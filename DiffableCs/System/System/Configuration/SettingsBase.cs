namespace System.Configuration;

[DefaultMember("Item")]
public abstract class SettingsBase
{

	public virtual SettingsContext Context
	{
		 get { } //Length: 56
	}

	public bool IsSynchronized
	{
		 get { } //Length: 56
	}

	public virtual object Item
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public virtual SettingsPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public virtual SettingsPropertyValueCollection PropertyValues
	{
		 get { } //Length: 56
	}

	public virtual SettingsProviderCollection Providers
	{
		 get { } //Length: 56
	}

	protected SettingsBase() { }

	public virtual SettingsContext get_Context() { }

	public bool get_IsSynchronized() { }

	public virtual object get_Item(string propertyName) { }

	public virtual SettingsPropertyCollection get_Properties() { }

	public virtual SettingsPropertyValueCollection get_PropertyValues() { }

	public virtual SettingsProviderCollection get_Providers() { }

	public void Initialize(SettingsContext context, SettingsPropertyCollection properties, SettingsProviderCollection providers) { }

	public virtual void Save() { }

	public virtual void set_Item(string propertyName, object value) { }

	public static SettingsBase Synchronized(SettingsBase settingsBase) { }

}

