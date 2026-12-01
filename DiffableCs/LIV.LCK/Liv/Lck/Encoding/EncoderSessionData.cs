namespace Liv.Lck.Encoding;

internal struct EncoderSessionData
{
	private ulong <EncodedVideoFrames>k__BackingField; //Field offset: 0x0
	private ulong <EncodedAudioSamplesPerChannel>k__BackingField; //Field offset: 0x8
	private float <CaptureTimeSeconds>k__BackingField; //Field offset: 0x10

	public float CaptureTimeSeconds
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong EncodedAudioSamplesPerChannel
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong EncodedVideoFrames
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float get_CaptureTimeSeconds() { }

	public ulong get_EncodedAudioSamplesPerChannel() { }

	public ulong get_EncodedVideoFrames() { }

	public void set_CaptureTimeSeconds(float value) { }

	public void set_EncodedAudioSamplesPerChannel(ulong value) { }

	public void set_EncodedVideoFrames(ulong value) { }

}

