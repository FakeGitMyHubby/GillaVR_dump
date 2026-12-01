namespace UnityEngine.XR.Management;

public sealed class XRConfigurationDataAttribute : Attribute
{
	private string <displayName>k__BackingField; //Field offset: 0x10
	private string <buildSettingsKey>k__BackingField; //Field offset: 0x18

	public string buildSettingsKey
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string displayName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private XRConfigurationDataAttribute() { }

	public XRConfigurationDataAttribute(string displayName, string buildSettingsKey) { }

	public string get_buildSettingsKey() { }

	public string get_displayName() { }

	public void set_buildSettingsKey(string value) { }

	public void set_displayName(string value) { }

}

