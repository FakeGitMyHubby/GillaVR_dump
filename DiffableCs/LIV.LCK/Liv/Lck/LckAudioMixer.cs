namespace Liv.Lck;

internal class LckAudioMixer : T, List<TagModel>, T
{
	private const int TrackTimeDifferenceToleranceMilli = null; //Field offset: 0x0
	private static readonly ProfilerMarker _lateUpdateProfileMarker; //Field offset: 0x0
	private const int _targetAudioBufferLength = null; //Field offset: 0x0
	private const float GillaPeakCeiling = null; //Field offset: 0x0
	private const float GillaPeakReleaseSeconds = null; //Field offset: 0x0
	private const int NumberOfChannels = null; //Field offset: 0x0
	private ILckAudioSource _gameAudioSource; //Field offset: 0x10
	private bool _isGameAudioMuted; //Field offset: 0x18
	private float _gameAudioGain; //Field offset: 0x1C
	private Queue<float> _gameAudioQueue; //Field offset: 0x20
	private ILckAudioSource _nativeMicrophoneCapture; //Field offset: 0x28
	private bool _isMicrophoneMuted; //Field offset: 0x30
	private float _microphoneGain; //Field offset: 0x34
	private Queue<float> _microphoneQueue; //Field offset: 0x38
	private AudioBuffer _micAudioBuffer; //Field offset: 0x40
	private float _lastMicrophoneLevel; //Field offset: 0x48
	private AudioBuffer _gameAudioBuffer; //Field offset: 0x50
	private float _lastGameAudioLevel; //Field offset: 0x58
	private AudioBuffer _mixedAudioBuffer; //Field offset: 0x60
	private int _remainingGameAudioValuesToAdjust; //Field offset: 0x68
	private int _gameAudioValueCountOffset; //Field offset: 0x6C
	private readonly int _sampleRate; //Field offset: 0x70
	private Component _audioCaptureMarker; //Field offset: 0x78
	private ILckAudioLimiter _lckAudioLimiterHard; //Field offset: 0x80
	private ILckAudioLimiter _lckAudioLimiterSoft; //Field offset: 0x88
	private ILckAudioLimiter _lckAudioLimiterCurve; //Field offset: 0x90
	private Nullable<float> _micCaptureStartRecordingTime; //Field offset: 0x98
	private int _totalGameSamples; //Field offset: 0xA0
	private int _totalMicSamples; //Field offset: 0xA4
	private float _gillaPeakEnvelope; //Field offset: 0xA8
	private float _gillaPeakRelease; //Field offset: 0xAC

	private static LckAudioMixer() { }

	public LckAudioMixer(ILckEventBus eventBus, ILckOutputConfigurer outputConfigurer) { }

	private float ApplyLimiter(float mixedAudioRaw) { }

	private static float CalculateRootMeanSquare(AudioBuffer audioBuffer) { }

	private bool CheckMicAudioPermissions() { }

	private int CountAvailableGameBlocks() { }

	private int CountAvailableMicrophoneBlocks() { }

	private int DetermineAvailableBlockCount(bool shouldIncludeMicAudio) { }

	public void DisableCapture() { }

	public void Dispose() { }

	public void EnableCapture() { }

	private void EnqueueGameBufferSamples() { }

	private void EnqueueMicBufferSamples() { }

	private void EnsureAudioSourceSamplesWithinTolerance(string audioSourceName, float captureTime, Queue<float> audioSourceQueue, ref int audioSourceRunningSampleCount) { }

	private void GameAudioDataCallback(AudioBuffer audioBuffer) { }

	public float GetGameOutputLevel() { }

	public LckResult<bool> GetMicrophoneCaptureActive() { }

	public float GetMicrophoneOutputLevel() { }

	public AudioBuffer GetMixedAudio(float recordingTime) { }

	private float GillaPeakLimit(float x) { }

	public LckResult<bool> IsGameAudioMute() { }

	public void LateUpdate() { }

	private void MicrophoneAudioDataCallback(AudioBuffer audioBuffer) { }

	private AudioBuffer MixAudioArrays(float recordingTime) { }

	private AudioBuffer MixBlocksIntoMixedAudioBuffer(bool shouldIncludeMicAudio, int blocks) { }

	private void OnEncoderStarted(EncoderStartedEvent encoderStartedEvent) { }

	private static void PadWithSilence(Queue<float> audioQueue, int samplesToAdd, ref int runningSampleCount) { }

	private void PrepareGameAudioSyncOffset() { }

	public void ReadAvailableAudioData() { }

	public void SetGameAudioGain(float gain) { }

	public LckResult SetGameAudioMute(bool isMute) { }

	public LckResult SetMicrophoneCaptureActive(bool active) { }

	public void SetMicrophoneGain(float gain) { }

	private bool VerifyAudioCaptureComponent() { }

}

