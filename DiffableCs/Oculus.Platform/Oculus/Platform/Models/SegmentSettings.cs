namespace Oculus.Platform.Models;

[Preserve]
public class SegmentSettings
{
	[CompilerGenerated]
	private string[] <Cosmetics>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Difficulty>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <GameMode>k__BackingField; //Field offset: 0x20

	[JsonProperty("cosmetics")]
	[Preserve]
	public string[] Cosmetics
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("difficulty")]
	[Preserve]
	public string Difficulty
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("game_mode")]
	[Preserve]
	public string GameMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SegmentSettings() { }

	[CompilerGenerated]
	public string[] get_Cosmetics() { }

	[CompilerGenerated]
	public string get_Difficulty() { }

	[CompilerGenerated]
	public string get_GameMode() { }

	[CompilerGenerated]
	public void set_Cosmetics(string[] value) { }

	[CompilerGenerated]
	public void set_Difficulty(string value) { }

	[CompilerGenerated]
	public void set_GameMode(string value) { }

	public string ToJson() { }

}

