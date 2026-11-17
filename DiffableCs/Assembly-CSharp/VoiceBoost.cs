//Type is in global namespace

[RequireComponent(typeof(AudioSource))]
public class VoiceBoost : MonoBehaviour
{
	private const float Knee = null; //Field offset: 0x0
	[Range(1, 6)]
	[Tooltip("How many times louder: 2.5 is about +8 dB, 4 about +12 dB.")]
	public float gain; //Field offset: 0x20

	public VoiceBoost() { }

	private void OnAudioFilterRead(float[] data, int channels) { }

	private void OnEnable() { }

}

