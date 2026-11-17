namespace System.Configuration;

[AttributeUsage(128)]
public sealed class SettingsDescriptionAttribute : Attribute
{

	public string Description
	{
		 get { } //Length: 56
	}

	public SettingsDescriptionAttribute(string description) { }

	public string get_Description() { }

}

