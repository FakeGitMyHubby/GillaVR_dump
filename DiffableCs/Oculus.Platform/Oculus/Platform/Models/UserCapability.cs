namespace Oculus.Platform.Models;

[Preserve]
public class UserCapability
{
	[CompilerGenerated]
	private string <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsEnabled>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <ReasonCode>k__BackingField; //Field offset: 0x28

	[JsonProperty("description")]
	[Preserve]
	public string Description
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("is_enabled")]
	[Preserve]
	public bool IsEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("name")]
	[Preserve]
	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("reason_code")]
	[Preserve]
	public string ReasonCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public UserCapability() { }

	[CompilerGenerated]
	public string get_Description() { }

	[CompilerGenerated]
	public bool get_IsEnabled() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public string get_ReasonCode() { }

	[CompilerGenerated]
	public void set_Description(string value) { }

	[CompilerGenerated]
	public void set_IsEnabled(bool value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_ReasonCode(string value) { }

	public string ToJson() { }

}

