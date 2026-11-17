namespace Oculus.Platform.Models;

[Preserve]
public class ApplicationVersion
{
	[CompilerGenerated]
	private int <CurrentCode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <CurrentName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <LatestCode>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <LatestName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private long <ReleaseDate>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Size>k__BackingField; //Field offset: 0x38

	[JsonProperty("currentVersionCode")]
	[Preserve]
	public int CurrentCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("currentVersion")]
	[Preserve]
	public string CurrentName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("latestVersionCode")]
	[Preserve]
	public int LatestCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("latestVersion")]
	[Preserve]
	public string LatestName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("releaseDate")]
	[Preserve]
	public long ReleaseDate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("size")]
	[Preserve]
	public string Size
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ApplicationVersion() { }

	[CompilerGenerated]
	public int get_CurrentCode() { }

	[CompilerGenerated]
	public string get_CurrentName() { }

	[CompilerGenerated]
	public int get_LatestCode() { }

	[CompilerGenerated]
	public string get_LatestName() { }

	[CompilerGenerated]
	public long get_ReleaseDate() { }

	[CompilerGenerated]
	public string get_Size() { }

	[CompilerGenerated]
	public void set_CurrentCode(int value) { }

	[CompilerGenerated]
	public void set_CurrentName(string value) { }

	[CompilerGenerated]
	public void set_LatestCode(int value) { }

	[CompilerGenerated]
	public void set_LatestName(string value) { }

	[CompilerGenerated]
	public void set_ReleaseDate(long value) { }

	[CompilerGenerated]
	public void set_Size(string value) { }

	public string ToJson() { }

}

