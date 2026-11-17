namespace Oculus.Platform;

[Preserve]
public class NetSyncOptions
{
	[JsonProperty("voip_group")]
	[Preserve]
	public string VoipGroup; //Field offset: 0x10
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.NetSyncVoipStreamMode>))]
	[JsonProperty("voip_stream_default")]
	[Preserve]
	public NetSyncVoipStreamMode VoipStreamDefault; //Field offset: 0x18
	[JsonProperty("zone_id")]
	[Preserve]
	public string ZoneId; //Field offset: 0x20

	[Preserve]
	public NetSyncOptions() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetVoipGroup(string value) { }

	[Preserve]
	public void SetVoipStreamDefault(NetSyncVoipStreamMode value) { }

	[Preserve]
	public void SetZoneId(string value) { }

	public string ToJson() { }

}

