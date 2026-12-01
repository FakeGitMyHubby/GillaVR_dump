namespace Oculus.Platform;

public class NetSyncOptions
{
	public string VoipGroup; //Field offset: 0x10
	public NetSyncVoipStreamMode VoipStreamDefault; //Field offset: 0x18
	public string ZoneId; //Field offset: 0x20

	public NetSyncOptions() { }

	protected override void Finalize() { }

	public void SetVoipGroup(string value) { }

	public void SetVoipStreamDefault(NetSyncVoipStreamMode value) { }

	public void SetZoneId(string value) { }

	public string ToJson() { }

}

