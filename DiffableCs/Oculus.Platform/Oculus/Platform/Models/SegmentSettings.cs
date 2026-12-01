namespace Oculus.Platform.Models;

public class SegmentSettings
{
	private string[] <Cosmetics>k__BackingField; //Field offset: 0x10
	private string <Difficulty>k__BackingField; //Field offset: 0x18
	private string <GameMode>k__BackingField; //Field offset: 0x20

	public string[] Cosmetics
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Difficulty
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string GameMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SegmentSettings() { }

	public string[] get_Cosmetics() { }

	public string get_Difficulty() { }

	public string get_GameMode() { }

	public void set_Cosmetics(string[] value) { }

	public void set_Difficulty(string value) { }

	public void set_GameMode(string value) { }

	public string ToJson() { }

}

