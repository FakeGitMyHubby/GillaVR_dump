namespace Oculus.Platform.Models;

public class ApplicationVersion
{
	private int <CurrentCode>k__BackingField; //Field offset: 0x10
	private string <CurrentName>k__BackingField; //Field offset: 0x18
	private int <LatestCode>k__BackingField; //Field offset: 0x20
	private string <LatestName>k__BackingField; //Field offset: 0x28
	private long <ReleaseDate>k__BackingField; //Field offset: 0x30
	private string <Size>k__BackingField; //Field offset: 0x38

	public int CurrentCode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string CurrentName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int LatestCode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string LatestName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long ReleaseDate
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Size
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ApplicationVersion() { }

	public int get_CurrentCode() { }

	public string get_CurrentName() { }

	public int get_LatestCode() { }

	public string get_LatestName() { }

	public long get_ReleaseDate() { }

	public string get_Size() { }

	public void set_CurrentCode(int value) { }

	public void set_CurrentName(string value) { }

	public void set_LatestCode(int value) { }

	public void set_LatestName(string value) { }

	public void set_ReleaseDate(long value) { }

	public void set_Size(string value) { }

	public string ToJson() { }

}

