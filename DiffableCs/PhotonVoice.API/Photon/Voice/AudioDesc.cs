namespace Photon.Voice;

public class AudioDesc : T, PlayFabRequestEvent<AddUsernamePasswordRequest>
{
	private int <SamplingRate>k__BackingField; //Field offset: 0x10
	private int <Channels>k__BackingField; //Field offset: 0x14
	private string <Error>k__BackingField; //Field offset: 0x18

	public int Channels
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string Error
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int SamplingRate
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public AudioDesc(int samplingRate, int channels, string error) { }

	public void Dispose() { }

	public int get_Channels() { }

	public string get_Error() { }

	public int get_SamplingRate() { }

	private void set_Channels(int value) { }

	private void set_Error(string value) { }

	private void set_SamplingRate(int value) { }

}

