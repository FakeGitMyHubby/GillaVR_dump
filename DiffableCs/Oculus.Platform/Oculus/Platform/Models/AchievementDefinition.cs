namespace Oculus.Platform.Models;

public class AchievementDefinition
{
	private AchievementType <Type>k__BackingField; //Field offset: 0x10
	private string <Name>k__BackingField; //Field offset: 0x18
	private uint <BitfieldLength>k__BackingField; //Field offset: 0x20
	private ulong <Target>k__BackingField; //Field offset: 0x28

	public uint BitfieldLength
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong Target
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AchievementType Type
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AchievementDefinition() { }

	public uint get_BitfieldLength() { }

	public string get_Name() { }

	public ulong get_Target() { }

	public AchievementType get_Type() { }

	public void set_BitfieldLength(uint value) { }

	public void set_Name(string value) { }

	public void set_Target(ulong value) { }

	public void set_Type(AchievementType value) { }

	public string ToJson() { }

}

