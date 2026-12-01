namespace Oculus.Platform;

public class VoipOptions
{
	public VoipBitrate BitrateForNewConnections; //Field offset: 0x10
	public VoipDtxState CreateNewConnectionUseDtx; //Field offset: 0x14

	public VoipOptions() { }

	protected override void Finalize() { }

	public void SetBitrateForNewConnections(VoipBitrate value) { }

	public void SetCreateNewConnectionUseDtx(VoipDtxState value) { }

	public string ToJson() { }

}

