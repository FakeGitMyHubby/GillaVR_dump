//Type is in global namespace

public class VoiceBoost : MonoBehaviour
{
	public float gain; //Field offset: 0x20
	private float envelope; //Field offset: 0x24
	private float release; //Field offset: 0x28

	public VoiceBoost() { }

	private void OnAudioFilterRead(float[] data, int channels) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void RateChanged(bool deviceWasChanged) { }

	public static float Release(int rate) { }

}

