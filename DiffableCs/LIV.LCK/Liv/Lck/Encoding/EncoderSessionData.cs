namespace Liv.Lck.Encoding;

internal struct EncoderSessionData
{
	[CompilerGenerated]
	private ulong <EncodedVideoFrames>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ulong <EncodedAudioSamplesPerChannel>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private float <CaptureTimeSeconds>k__BackingField; //Field offset: 0x10

	public float CaptureTimeSeconds
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ulong EncodedAudioSamplesPerChannel
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ulong EncodedVideoFrames
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public float get_CaptureTimeSeconds() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_EncodedAudioSamplesPerChannel() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ulong get_EncodedVideoFrames() { }

	[CompilerGenerated]
	public void set_CaptureTimeSeconds(float value) { }

	[CompilerGenerated]
	public void set_EncodedAudioSamplesPerChannel(ulong value) { }

	[CompilerGenerated]
	public void set_EncodedVideoFrames(ulong value) { }

}

