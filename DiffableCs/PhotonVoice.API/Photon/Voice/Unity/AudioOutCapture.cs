namespace Photon.Voice.Unity;

public class AudioOutCapture : MonoBehaviour
{
	private Action<float[], int> OnAudioFrame; //Field offset: 0x20

	public event Action<float[], int> OnAudioFrame
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public AudioOutCapture() { }

	public void add_OnAudioFrame(Action<float[], int> value) { }

	private void OnAudioFilterRead(float[] frame, int channels) { }

	public void remove_OnAudioFrame(Action<float[], int> value) { }

}

