namespace Photon.Voice.Unity;

public class AudioOutCapture : MonoBehaviour
{
	[CompilerGenerated]
	private Action<float[], int> OnAudioFrame; //Field offset: 0x20

	public event Action<float[], int> OnAudioFrame
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public AudioOutCapture() { }

	[CompilerGenerated]
	public void add_OnAudioFrame(Action<float[], int> value) { }

	private void OnAudioFilterRead(float[] frame, int channels) { }

	[CompilerGenerated]
	public void remove_OnAudioFrame(Action<float[], int> value) { }

}

