namespace System.Configuration;

public sealed class ClientSettingsSection : ConfigurationSection
{

	protected override ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public SettingElementCollection Settings
	{
		 get { } //Length: 56
	}

	public ClientSettingsSection() { }

	protected override ConfigurationPropertyCollection get_Properties() { }

	public SettingElementCollection get_Settings() { }

}

