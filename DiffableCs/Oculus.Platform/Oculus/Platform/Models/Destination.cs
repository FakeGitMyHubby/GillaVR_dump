namespace Oculus.Platform.Models;

public class Destination
{
	private string <ApiName>k__BackingField; //Field offset: 0x10
	private string <DeeplinkMessage>k__BackingField; //Field offset: 0x18
	private string <DisplayName>k__BackingField; //Field offset: 0x20
	private string <ShareableUri>k__BackingField; //Field offset: 0x28

	public string ApiName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string DeeplinkMessage
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string DisplayName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string ShareableUri
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Destination() { }

	public string get_ApiName() { }

	public string get_DeeplinkMessage() { }

	public string get_DisplayName() { }

	public string get_ShareableUri() { }

	public void set_ApiName(string value) { }

	public void set_DeeplinkMessage(string value) { }

	public void set_DisplayName(string value) { }

	public void set_ShareableUri(string value) { }

	public string ToJson() { }

}

