namespace Oculus.Platform.Models;

[Preserve]
public class InstalledApplication
{
	[CompilerGenerated]
	private string <ApplicationId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <PackageName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Status>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <VersionCode>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <VersionName>k__BackingField; //Field offset: 0x30

	[JsonProperty("application_id")]
	[Preserve]
	public string ApplicationId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("package_name")]
	[Preserve]
	public string PackageName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("status")]
	[Preserve]
	public string Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("version_code")]
	[Preserve]
	public int VersionCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("version_name")]
	[Preserve]
	public string VersionName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public InstalledApplication() { }

	[CompilerGenerated]
	public string get_ApplicationId() { }

	[CompilerGenerated]
	public string get_PackageName() { }

	[CompilerGenerated]
	public string get_Status() { }

	[CompilerGenerated]
	public int get_VersionCode() { }

	[CompilerGenerated]
	public string get_VersionName() { }

	[CompilerGenerated]
	public void set_ApplicationId(string value) { }

	[CompilerGenerated]
	public void set_PackageName(string value) { }

	[CompilerGenerated]
	public void set_Status(string value) { }

	[CompilerGenerated]
	public void set_VersionCode(int value) { }

	[CompilerGenerated]
	public void set_VersionName(string value) { }

	public string ToJson() { }

}

