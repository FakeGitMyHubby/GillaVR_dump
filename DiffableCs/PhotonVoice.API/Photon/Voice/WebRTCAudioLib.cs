namespace Photon.Voice;

public class WebRTCAudioLib
{
	public enum Error : int
	{
		kNoError = null,
		kUnspecifiedError = null,
		kCreationFailedError = null,
		kUnsupportedComponentError = null,
		kUnsupportedFunctionError = null,
		kNullPointerError = null,
		kBadParameterError = null,
		kBadSampleRateError = null,
		kBadDataLengthError = null,
		kBadNumberChannelsError = null,
		kFileError = null,
		kStreamParameterNotSetError = null,
		kNotEnabledError = null,
		kBadStreamParameterWarning = null,
	}

	[DefaultMember("Item")]
	public struct PlaneSet
	{
		private nint plane0; //Field offset: 0x0
		private nint plane1; //Field offset: 0x8
		private nint plane2; //Field offset: 0x10
		private nint plane3; //Field offset: 0x18
		[CompilerGenerated]
		private int <Length>k__BackingField; //Field offset: 0x20

		public nint Item
		{
			 get { } //Length: 72
			 set { } //Length: 64
		}

		public int Length
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public PlaneSet(int length, nint p0 = null, nint p1 = null, nint p2 = null, nint p3 = null) { }

		public nint get_Item(int key) { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_Length() { }

		public void set_Item(int key, nint value) { }

		[CompilerGenerated]
		private void set_Length(int value) { }

	}

	private const string lib_name = null; //Field offset: 0x0

	public WebRTCAudioLib() { }

	public static nint webrtc_audio_processor_create(int samplingRate, int channels, int frameSize, int revSamplingRate, int revChannels) { }

	public static void webrtc_audio_processor_destroy(nint proc) { }

	public static int webrtc_audio_processor_init(nint proc) { }

	public static int webrtc_audio_processor_process(nint proc, short[] buffer, int offset, out bool voiceDetected) { }

	public static int webrtc_audio_processor_process_reverse(nint proc, short[] buffer, int bufferSize) { }

	public static int webrtc_audio_processor_set_param(nint proc, int param, int v) { }

}

