namespace Oculus.Platform.Models;

public class AchievementProgress
{
	private string <Bitfield>k__BackingField; //Field offset: 0x10
	private ulong <Count>k__BackingField; //Field offset: 0x18
	private bool <IsUnlocked>k__BackingField; //Field offset: 0x20
	private string <Name>k__BackingField; //Field offset: 0x28
	private DateTime <UnlockTime>k__BackingField; //Field offset: 0x30

	public string Bitfield
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong Count
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsUnlocked
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateTime UnlockTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AchievementProgress() { }

	public string get_Bitfield() { }

	public ulong get_Count() { }

	public bool get_IsUnlocked() { }

	public string get_Name() { }

	public DateTime get_UnlockTime() { }

	public void set_Bitfield(string value) { }

	public void set_Count(ulong value) { }

	public void set_IsUnlocked(bool value) { }

	public void set_Name(string value) { }

	public void set_UnlockTime(DateTime value) { }

	public string ToJson() { }

}

