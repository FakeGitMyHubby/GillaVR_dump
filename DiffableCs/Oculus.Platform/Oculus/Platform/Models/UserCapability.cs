namespace Oculus.Platform.Models;

public class UserCapability
{
	private string <Description>k__BackingField; //Field offset: 0x10
	private bool <IsEnabled>k__BackingField; //Field offset: 0x18
	private string <Name>k__BackingField; //Field offset: 0x20
	private string <ReasonCode>k__BackingField; //Field offset: 0x28

	public string Description
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string ReasonCode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public UserCapability() { }

	public string get_Description() { }

	public bool get_IsEnabled() { }

	public string get_Name() { }

	public string get_ReasonCode() { }

	public void set_Description(string value) { }

	public void set_IsEnabled(bool value) { }

	public void set_Name(string value) { }

	public void set_ReasonCode(string value) { }

	public string ToJson() { }

}

