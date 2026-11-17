namespace Oculus.Platform.Models;

[Preserve]
public class AchievementUpdate
{
	[CompilerGenerated]
	private bool <JustUnlocked>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18

	[JsonProperty("just_unlocked")]
	[Preserve]
	public bool JustUnlocked
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("api_name")]
	[Preserve]
	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AchievementUpdate() { }

	[CompilerGenerated]
	public bool get_JustUnlocked() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public void set_JustUnlocked(bool value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	public string ToJson() { }

}

