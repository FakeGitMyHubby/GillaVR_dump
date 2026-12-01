namespace System.Configuration;

public sealed class SettingsGroupNameAttribute : Attribute
{

	public string GroupName
	{
		 get { } //Length: 56
	}

	public SettingsGroupNameAttribute(string groupName) { }

	public string get_GroupName() { }

}

