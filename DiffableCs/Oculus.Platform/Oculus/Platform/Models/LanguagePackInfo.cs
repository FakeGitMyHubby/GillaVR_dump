namespace Oculus.Platform.Models;

[Preserve]
public class LanguagePackInfo
{
	[CompilerGenerated]
	private string <EnglishName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <NativeName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Tag>k__BackingField; //Field offset: 0x20

	[JsonProperty("english_name")]
	[Preserve]
	public string EnglishName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("native_name")]
	[Preserve]
	public string NativeName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("tag")]
	[Preserve]
	public string Tag
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LanguagePackInfo() { }

	[CompilerGenerated]
	public string get_EnglishName() { }

	[CompilerGenerated]
	public string get_NativeName() { }

	[CompilerGenerated]
	public string get_Tag() { }

	[CompilerGenerated]
	public void set_EnglishName(string value) { }

	[CompilerGenerated]
	public void set_NativeName(string value) { }

	[CompilerGenerated]
	public void set_Tag(string value) { }

	public string ToJson() { }

}

