namespace Oculus.Platform.Models;

[Preserve]
public class Destination
{
	[CompilerGenerated]
	private string <ApiName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <DeeplinkMessage>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <DisplayName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <ShareableUri>k__BackingField; //Field offset: 0x28

	[JsonProperty("api_name")]
	[Preserve]
	public string ApiName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("deeplink_message")]
	[Preserve]
	public string DeeplinkMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("display_name")]
	[Preserve]
	public string DisplayName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("shareable_uri")]
	[Preserve]
	public string ShareableUri
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Destination() { }

	[CompilerGenerated]
	public string get_ApiName() { }

	[CompilerGenerated]
	public string get_DeeplinkMessage() { }

	[CompilerGenerated]
	public string get_DisplayName() { }

	[CompilerGenerated]
	public string get_ShareableUri() { }

	[CompilerGenerated]
	public void set_ApiName(string value) { }

	[CompilerGenerated]
	public void set_DeeplinkMessage(string value) { }

	[CompilerGenerated]
	public void set_DisplayName(string value) { }

	[CompilerGenerated]
	public void set_ShareableUri(string value) { }

	public string ToJson() { }

}

