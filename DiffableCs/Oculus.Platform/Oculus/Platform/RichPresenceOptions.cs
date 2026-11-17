namespace Oculus.Platform;

[Preserve]
public class RichPresenceOptions
{
	[JsonProperty("api_name")]
	[Preserve]
	public string ApiName; //Field offset: 0x10
	[JsonProperty("deeplink_message_override")]
	[Preserve]
	public string DeeplinkMessageOverride; //Field offset: 0x18
	[JsonProperty("is_joinable")]
	[Preserve]
	public bool IsJoinable; //Field offset: 0x20

	[Preserve]
	public RichPresenceOptions() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetApiName(string value) { }

	[Preserve]
	public void SetDeeplinkMessageOverride(string value) { }

	[Preserve]
	public void SetIsJoinable(bool value) { }

	public string ToJson() { }

}

