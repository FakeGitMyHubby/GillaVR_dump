namespace Photon.Voice.Unity.UtilityScripts;

public class SaveOutgoingStreamToFile : VoiceComponent
{
	private sealed class <>c__DisplayClass5_0
	{
		public WaveWriter waveWriter; //Field offset: 0x10
		public SaveIncomingStreamToFile <>4__this; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <OnRemoteVoiceAdded>b__0(FrameOut<float> f) { }

		internal void <OnRemoteVoiceAdded>b__1() { }

	}

	private class OutgoingStreamSaverFloat : T, PlayFabRequestEvent<InviteToLobbyRequest>
	{
		private WaveWriter wavWriter; //Field offset: 0x10

		public OutgoingStreamSaverFloat(WaveWriter waveWriter) { }

		public void Dispose() { }

		public float[] Process(float[] buf) { }

	}

	private WaveWriter wavWriter; //Field offset: 0x28

	public SaveOutgoingStreamToFile() { }

	private string GetFilePath() { }

	private void PhotonVoiceCreated(PhotonVoiceCreatedParams photonVoiceCreatedParams) { }

	private void PhotonVoiceRemoved() { }

}

