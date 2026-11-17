namespace Photon.Voice.Unity;

public class AudioClipWrapper : IEnumerator<int>, T, IEnumerator<nint>, T
{
	private AudioClip audioClip; //Field offset: 0x10
	private int readPos; //Field offset: 0x18
	private float startTime; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <Loop>k__BackingField; //Field offset: 0x20
	private bool playing; //Field offset: 0x21
	[CompilerGenerated]
	private string <Error>k__BackingField; //Field offset: 0x28

	public int Channels
	{
		 get { } //Length: 24
	}

	public string Error
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Loop
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int SamplingRate
	{
		 get { } //Length: 24
	}

	public AudioClipWrapper(AudioClip audioClip) { }

	public void Dispose() { }

	public int get_Channels() { }

	[CompilerGenerated]
	public string get_Error() { }

	[CompilerGenerated]
	public bool get_Loop() { }

	public int get_SamplingRate() { }

	public bool Read(float[] buffer) { }

	[CompilerGenerated]
	private void set_Error(string value) { }

	[CompilerGenerated]
	public void set_Loop(bool value) { }

}

