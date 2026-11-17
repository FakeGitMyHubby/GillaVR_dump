namespace Liv.Lck.NativeMicrophone;

public class LckNativeMicrophone : IElementReaderWriter<V>, T
{
	[CompilerGenerated]
	private struct <DeleteMatchingFilesAsync>d__6 : IElementReaderWriter<V>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string filePath; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[UnmanagedFunctionPointer(2)]
	private delegate AudioDataCallbackDelegate
	{

		public AudioDataCallbackDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint dataPtr, int length, ulong audioCaptureKey, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint dataPtr, int length, ulong audioCaptureKey) { }

	}

	public enum ReturnCode : uint
	{
		Ok = null,
		Error = null,
		InvalidKey = null,
		DefaultInputDeviceError = null,
		BuildStreamError = null,
		NoAudioData = null,
		LoggerAlreadySet = null,
		CaptureNotStarted = null,
	}

	private static Dictionary<ulong, LckNativeMicrophone> _instances; //Field offset: 0x0
	private const string __DllName = null; //Field offset: 0x0
	private ulong _nativeInstance; //Field offset: 0x10
	private AudioDataCallbackDelegate _callback; //Field offset: 0x18
	private AudioBuffer _audioBuffer; //Field offset: 0x20
	private nint _callbackPtr; //Field offset: 0x28
	private bool _isCapturing; //Field offset: 0x30
	private bool _shouldDisableCapture; //Field offset: 0x31
	private bool _shouldEnableCapture; //Field offset: 0x32
	private Task _setMicStateTask; //Field offset: 0x38

	private static LckNativeMicrophone() { }

	public LckNativeMicrophone(int sampleRate) { }

	[CompilerGenerated]
	private Task <DisableCapture>b__25_0() { }

	[CompilerGenerated]
	private Task <EnableCapture>b__24_0() { }

	[MonoPInvokeCallback(typeof(AudioDataCallbackDelegate))]
	private static void AudioDataCallback(nint dataPtr, int length, ulong audioCaptureKey) { }

	public void DisableCapture() { }

	public void Dispose() { }

	public void EnableCapture() { }

	public void GetAudioData(AudioDataCallbackDelegate callback) { }

	[RuntimeInitializeOnLoadMethod(2)]
	public static void InitMicrophone() { }

	public bool IsCapturing() { }

	private static ReturnCode microphone_capture_free(ulong audioCaptureKey) { }

	private static ReturnCode microphone_capture_get_audio(ulong audioCaptureKey, nint callback) { }

	private static ulong microphone_capture_new(uint sampleRate) { }

	private static ReturnCode microphone_capture_start(ulong audioCaptureKey) { }

	private static ReturnCode microphone_capture_stop(ulong audioCaptureKey) { }

	private static void set_max_log_level(LogLevel levelFilter) { }

	public static void SetMaxLogLevel(LogLevel logLevel) { }

	[AsyncStateMachine(typeof(<SetMicrophoneCaptureActive>d__26))]
	private Task SetMicrophoneCaptureActive(bool active) { }

}

