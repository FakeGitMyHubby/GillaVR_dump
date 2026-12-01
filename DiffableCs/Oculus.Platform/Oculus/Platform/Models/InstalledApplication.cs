namespace Oculus.Platform.Models;

public class InstalledApplication
{
	private string <ApplicationId>k__BackingField; //Field offset: 0x10
	private string <PackageName>k__BackingField; //Field offset: 0x18
	private string <Status>k__BackingField; //Field offset: 0x20
	private int <VersionCode>k__BackingField; //Field offset: 0x28
	private string <VersionName>k__BackingField; //Field offset: 0x30

	public string ApplicationId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string PackageName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Status
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int VersionCode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string VersionName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public InstalledApplication() { }

	public string get_ApplicationId() { }

	public string get_PackageName() { }

	public string get_Status() { }

	public int get_VersionCode() { }

	public string get_VersionName() { }

	public void set_ApplicationId(string value) { }

	public void set_PackageName(string value) { }

	public void set_Status(string value) { }

	public void set_VersionCode(int value) { }

	public void set_VersionName(string value) { }

	public string ToJson() { }

}

