namespace Photon.Voice.Unity;

[AddComponentMenu("Photon Voice/Speaker AudioFilterRead")]
public class SpeakerAudioFilterRead : Speaker
{
	private AudioSyncBuffer<float> outBuffer; //Field offset: 0x60
	private int outputSampleRate; //Field offset: 0x68

	public SpeakerAudioFilterRead() { }

	protected override IAudioOut<float> CreateAudioOut() { }

	private void OnAudioFilterRead(float[] data, int channels) { }

}

