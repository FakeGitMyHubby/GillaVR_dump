namespace Oculus.Platform.Models;

public class ConsentStatusResult
{
	private ConsentStatus <Status>k__BackingField; //Field offset: 0x10
	private string <ConsentType>k__BackingField; //Field offset: 0x18
	private long <DecisionTime>k__BackingField; //Field offset: 0x20
	private string <Version>k__BackingField; //Field offset: 0x28

	public string ConsentType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long DecisionTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ConsentStatus Status
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Version
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ConsentStatusResult() { }

	public string get_ConsentType() { }

	public long get_DecisionTime() { }

	public ConsentStatus get_Status() { }

	public string get_Version() { }

	public void set_ConsentType(string value) { }

	public void set_DecisionTime(long value) { }

	public void set_Status(ConsentStatus value) { }

	public void set_Version(string value) { }

	public string ToJson() { }

}

