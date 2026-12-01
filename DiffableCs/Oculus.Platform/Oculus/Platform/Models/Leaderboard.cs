namespace Oculus.Platform.Models;

public class Leaderboard
{
	private string <ApiName>k__BackingField; //Field offset: 0x10
	private Destination <DestinationOptional>k__BackingField; //Field offset: 0x18
	private ulong <ID>k__BackingField; //Field offset: 0x20

	public string ApiName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Destination DestinationOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong ID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Leaderboard() { }

	public string get_ApiName() { }

	public Destination get_DestinationOptional() { }

	public ulong get_ID() { }

	public void set_ApiName(string value) { }

	public void set_DestinationOptional(Destination value) { }

	public void set_ID(ulong value) { }

	public string ToJson() { }

}

