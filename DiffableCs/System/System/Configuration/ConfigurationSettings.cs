namespace System.Configuration;

public sealed class ConfigurationSettings
{

	public static NameValueCollection AppSettings
	{
		 get { } //Length: 56
	}

	internal ConfigurationSettings() { }

	public static NameValueCollection get_AppSettings() { }

	public static object GetConfig(string sectionName) { }

}

