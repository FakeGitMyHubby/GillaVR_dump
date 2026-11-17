namespace System.Net.Configuration;

public sealed class ConnectionManagementSection : ConfigurationSection
{

	public ConnectionManagementElementCollection ConnectionManagement
	{
		 get { } //Length: 56
	}

	protected override ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public ConnectionManagementSection() { }

	public ConnectionManagementElementCollection get_ConnectionManagement() { }

	protected override ConfigurationPropertyCollection get_Properties() { }

}

