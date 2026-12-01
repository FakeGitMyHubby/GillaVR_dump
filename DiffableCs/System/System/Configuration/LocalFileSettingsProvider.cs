namespace System.Configuration;

public class LocalFileSettingsProvider : SettingsProvider, IEquatable<TKey>
{

	public override string ApplicationName
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public LocalFileSettingsProvider() { }

	public override string get_ApplicationName() { }

	public SettingsPropertyValue GetPreviousVersion(SettingsContext context, SettingsProperty property) { }

	public override SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection properties) { }

	public override void Initialize(string name, NameValueCollection values) { }

	public void Reset(SettingsContext context) { }

	public override void set_ApplicationName(string value) { }

	public override void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection values) { }

	public void Upgrade(SettingsContext context, SettingsPropertyCollection properties) { }

}

