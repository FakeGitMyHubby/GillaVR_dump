namespace POpusCodec;

internal class Wrapper
{
	private const string prefix_sym = null; //Field offset: 0x0
	private const string lib_name = null; //Field offset: 0x0
	public const bool AsyncAPI = null; //Field offset: 0x0
	private const string jsProxyPref = null; //Field offset: 0x0
	private const string ctl_entry_point_set = null; //Field offset: 0x0
	private const string ctl_entry_point_get = null; //Field offset: 0x0

	public Wrapper() { }

	public static int get_opus_decoder_ctl(nint st, OpusCtlGetRequest request) { }

	public static int get_opus_encoder_ctl(nint st, OpusCtlGetRequest request) { }

	private static void HandleStatusCode(OpusStatusCode statusCode, object[] info) { }

	private static int opus_decode(nint st, nint data, int len, short[] pcm, int frame_size, int decode_fec) { }

	public static int opus_decode(nint st, FrameBuffer data, float[] pcm, int frame_size, int decode_fec) { }

	public static int opus_decode(nint st, FrameBuffer data, short[] pcm, int frame_size, int decode_fec) { }

	public static int opus_decode_async(nint st, nint data, int len, int decodeFEC, bool eos) { }

	private static int opus_decode_float(nint st, nint data, int len, float[] pcm, int frame_size, int decode_fec) { }

	public static int opus_decode_float_async(nint st, nint data, int len, int decodeFEC, bool eos) { }

	public static nint opus_decoder_create(SamplingRate Fs, Channels channels, Action<nint, bool> dataCallbackStatic = null) { }

	private static int opus_decoder_ctl_get(nint st, OpusCtlGetRequest request, ref int value) { }

	private static int opus_decoder_ctl_set(nint st, OpusCtlSetRequest request, int value) { }

	public static void opus_decoder_destroy(nint st) { }

	private static int opus_decoder_get_size(Channels channels) { }

	private static OpusStatusCode opus_decoder_init(nint st, SamplingRate Fs, Channels channels) { }

	private static int opus_encode(nint st, short[] pcm, int frame_size, byte[] data, int max_data_bytes) { }

	public static int opus_encode(nint st, float[] pcm, int frame_size, byte[] data) { }

	public static int opus_encode(nint st, short[] pcm, int frame_size, byte[] data) { }

	private static int opus_encode_float(nint st, float[] pcm, int frame_size, byte[] data, int max_data_bytes) { }

	public static nint opus_encoder_create(SamplingRate Fs, Channels channels, OpusApplicationType application) { }

	private static int opus_encoder_ctl_get(nint st, OpusCtlGetRequest request, ref int value) { }

	private static int opus_encoder_ctl_set(nint st, OpusCtlSetRequest request, int value) { }

	public static void opus_encoder_destroy(nint st) { }

	private static int opus_encoder_get_size(Channels channels) { }

	private static OpusStatusCode opus_encoder_init(nint st, SamplingRate Fs, Channels channels, OpusApplicationType application) { }

	public static nint opus_get_version_string() { }

	public static int opus_packet_get_bandwidth(nint data) { }

	public static int opus_packet_get_nb_channels(byte[] data) { }

	private static nint opus_strerror(OpusStatusCode error) { }

	public static void set_opus_decoder_ctl(nint st, OpusCtlSetRequest request, int value) { }

	public static void set_opus_encoder_ctl(nint st, OpusCtlSetRequest request, int value) { }

}

