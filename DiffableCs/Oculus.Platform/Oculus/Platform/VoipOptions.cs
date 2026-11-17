namespace Oculus.Platform;

[Preserve]
public class VoipOptions
{
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.VoipBitrate>))]
	[JsonProperty("bitrate_for_new_connections")]
	[Preserve]
	public VoipBitrate BitrateForNewConnections; //Field offset: 0x10
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.VoipDtxState>))]
	[JsonProperty("create_new_connection_use_dtx")]
	[Preserve]
	public VoipDtxState CreateNewConnectionUseDtx; //Field offset: 0x14

	[Preserve]
	public VoipOptions() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetBitrateForNewConnections(VoipBitrate value) { }

	[Preserve]
	public void SetCreateNewConnectionUseDtx(VoipDtxState value) { }

	public string ToJson() { }

}

