namespace Photon.Voice.Unity;

internal class MicWrapperPusherOnAudioFilterRead : MonoBehaviour
{
	private float[] frame2; //Field offset: 0x20
	private Action<float[], int> OnAudioFrame; //Field offset: 0x28

	public event Action<float[], int> OnAudioFrame
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public MicWrapperPusherOnAudioFilterRead() { }

	public void add_OnAudioFrame(Action<float[], int> value) { }

	private void OnAudioFilterRead(float[] frame, int channels) { }

	public void remove_OnAudioFrame(Action<float[], int> value) { }

}

