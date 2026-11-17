namespace Oculus.Platform.Models;

[Preserve]
public class AchievementProgress
{
	[CompilerGenerated]
	private string <Bitfield>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <Count>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsUnlocked>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private DateTime <UnlockTime>k__BackingField; //Field offset: 0x30

	[JsonProperty("bitfield_progress")]
	[Preserve]
	public string Bitfield
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("count_progress")]
	[Preserve]
	public ulong Count
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("is_unlocked")]
	[Preserve]
	public bool IsUnlocked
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

	[JsonConverter(typeof(UnixDateTimeConverter))]
	[JsonProperty("unlock_time")]
	[Preserve]
	public DateTime UnlockTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AchievementProgress() { }

	[CompilerGenerated]
	public string get_Bitfield() { }

	[CompilerGenerated]
	public ulong get_Count() { }

	[CompilerGenerated]
	public bool get_IsUnlocked() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public DateTime get_UnlockTime() { }

	[CompilerGenerated]
	public void set_Bitfield(string value) { }

	[CompilerGenerated]
	public void set_Count(ulong value) { }

	[CompilerGenerated]
	public void set_IsUnlocked(bool value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_UnlockTime(DateTime value) { }

	public string ToJson() { }

}

