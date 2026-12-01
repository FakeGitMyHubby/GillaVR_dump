namespace Photon.Voice.Unity.UtilityScripts;

public class TestTone : MonoBehaviour
{
	private class OutgoingStreamSaverShort : T, PlayFabRequestEvent<JoinLobbyAsServerRequest>
	{
		private WaveWriter wavWriter; //Field offset: 0x10

		public OutgoingStreamSaverShort(WaveWriter waveWriter) { }

		public void Dispose() { }

		public short[] Process(short[] buf) { }

	}


	public TestTone() { }

	private void Start() { }

}

