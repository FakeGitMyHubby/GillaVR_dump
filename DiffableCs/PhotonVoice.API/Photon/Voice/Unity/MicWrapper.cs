namespace Photon.Voice.Unity;

public class MicWrapper : PlayFabRequestEvent<ConsumeItemRequest>, T, PlayFabRequestEvent<ConsumeItemRequest>, T
{
	private AudioClip mic; //Field offset: 0x10
	private string device; //Field offset: 0x18
	private ILogger logger; //Field offset: 0x20
	private string <Error>k__BackingField; //Field offset: 0x28
	private int micPrevPos; //Field offset: 0x30
	private int micLoopCnt; //Field offset: 0x34
	private int readAbsPos; //Field offset: 0x38

	public int Channels
	{
		 get { } //Length: 40
	}

	public string Error
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int SamplingRate
	{
		 get { } //Length: 40
	}

	public MicWrapper(string device, int suggestedFrequency, ILogger logger) { }

	public void Dispose() { }

	public int get_Channels() { }

	public string get_Error() { }

	public int get_SamplingRate() { }

	public bool Read(float[] buffer) { }

	private void set_Error(string value) { }

}

