namespace Oculus.Platform.Models;

[Preserve]
public class AchievementDefinition
{
	[CompilerGenerated]
	private AchievementType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private uint <BitfieldLength>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ulong <Target>k__BackingField; //Field offset: 0x28

	[JsonProperty("bitfield_length")]
	[Preserve]
	public uint BitfieldLength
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

	[JsonProperty("target")]
	[Preserve]
	public ulong Target
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.AchievementType>))]
	[JsonProperty("achievement_type")]
	[Preserve]
	public AchievementType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AchievementDefinition() { }

	[CompilerGenerated]
	public uint get_BitfieldLength() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public ulong get_Target() { }

	[CompilerGenerated]
	public AchievementType get_Type() { }

	[CompilerGenerated]
	public void set_BitfieldLength(uint value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Target(ulong value) { }

	[CompilerGenerated]
	public void set_Type(AchievementType value) { }

	public string ToJson() { }

}

