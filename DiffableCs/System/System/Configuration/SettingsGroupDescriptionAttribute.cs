namespace System.Configuration;

public sealed class SettingsGroupDescriptionAttribute : Attribute
{

	public string Description
	{
		 get { } //Length: 56
	}

	public SettingsGroupDescriptionAttribute(string description) { }

	public string get_Description() { }

}

