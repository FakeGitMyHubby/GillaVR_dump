namespace Photon.Voice;

public struct VoiceInfo
{
	private Codec <Codec>k__BackingField; //Field offset: 0x0
	private int <SamplingRate>k__BackingField; //Field offset: 0x4
	private int <Channels>k__BackingField; //Field offset: 0x8
	private int <FrameDurationUs>k__BackingField; //Field offset: 0xC
	private int <Bitrate>k__BackingField; //Field offset: 0x10
	private int <Width>k__BackingField; //Field offset: 0x14
	private int <Height>k__BackingField; //Field offset: 0x18
	private int <FPS>k__BackingField; //Field offset: 0x1C
	private int <KeyFrameInt>k__BackingField; //Field offset: 0x20
	private object <UserData>k__BackingField; //Field offset: 0x28

	public int Bitrate
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int Channels
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Codec Codec
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int FPS
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int FrameDurationSamples
	{
		 get { } //Length: 48
	}

	public int FrameDurationUs
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int FrameSize
	{
		 get { } //Length: 56
	}

	public int Height
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int KeyFrameInt
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int SamplingRate
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public object UserData
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int Width
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public static VoiceInfo CreateAudio(Codec codec, int samplingRate, int channels, int frameDurationUs, object userdata = null) { }

	public static VoiceInfo CreateAudioOpus(SamplingRate samplingRate, int channels, FrameDuration frameDurationUs, int bitrate, object userdata = null) { }

	public int get_Bitrate() { }

	public int get_Channels() { }

	public Codec get_Codec() { }

	public int get_FPS() { }

	public int get_FrameDurationSamples() { }

	public int get_FrameDurationUs() { }

	public int get_FrameSize() { }

	public int get_Height() { }

	public int get_KeyFrameInt() { }

	public int get_SamplingRate() { }

	public object get_UserData() { }

	public int get_Width() { }

	public void set_Bitrate(int value) { }

	public void set_Channels(int value) { }

	public void set_Codec(Codec value) { }

	public void set_FPS(int value) { }

	public void set_FrameDurationUs(int value) { }

	public void set_Height(int value) { }

	public void set_KeyFrameInt(int value) { }

	public void set_SamplingRate(int value) { }

	public void set_UserData(object value) { }

	public void set_Width(int value) { }

	public override string ToString() { }

}

