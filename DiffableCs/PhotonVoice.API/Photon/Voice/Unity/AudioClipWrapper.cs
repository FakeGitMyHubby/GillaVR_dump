namespace Photon.Voice.Unity;

public class AudioClipWrapper : T, PlayFabRequestEvent<ConfigurePSNEventStreamsRequest>, T, PlayFabRequestEvent<ConfirmPurchaseRequest>
{
	private AudioClip audioClip; //Field offset: 0x10
	private int readPos; //Field offset: 0x18
	private float startTime; //Field offset: 0x1C
	private bool <Loop>k__BackingField; //Field offset: 0x20
	private bool playing; //Field offset: 0x21
	private string <Error>k__BackingField; //Field offset: 0x28

	public int Channels
	{
		 get { } //Length: 24
	}

	public string Error
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Loop
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int SamplingRate
	{
		 get { } //Length: 24
	}

	public AudioClipWrapper(AudioClip audioClip) { }

	public void Dispose() { }

	public int get_Channels() { }

	public string get_Error() { }

	public bool get_Loop() { }

	public int get_SamplingRate() { }

	public bool Read(float[] buffer) { }

	private void set_Error(string value) { }

	public void set_Loop(bool value) { }

}

