namespace Oculus.Platform;

public class RichPresenceOptions
{
	public string ApiName; //Field offset: 0x10
	public string DeeplinkMessageOverride; //Field offset: 0x18
	public bool IsJoinable; //Field offset: 0x20

	public RichPresenceOptions() { }

	protected override void Finalize() { }

	public void SetApiName(string value) { }

	public void SetDeeplinkMessageOverride(string value) { }

	public void SetIsJoinable(bool value) { }

	public string ToJson() { }

}

