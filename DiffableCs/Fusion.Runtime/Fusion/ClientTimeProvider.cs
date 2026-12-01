namespace Fusion;

internal class ClientTimeProvider : InputFeatureUsage<bool>
{
	private const double Kd = null; //Field offset: 0x0
	private const float FeedbackSmoothingFactor = null; //Field offset: 0x0
	private const double InputOffsetSmoothingFactor = null; //Field offset: 0x0
	private const double InputDelaySmoothingFactor = null; //Field offset: 0x0
	private const double InterpDelaySmoothingFactor = null; //Field offset: 0x0
	private const double InterpDelayTempSmoothingFactor = null; //Field offset: 0x0
	private const double TargetInputOffsetSmoothingFactor = null; //Field offset: 0x0
	private const double TargetInputDelaySmoothingFactor = null; //Field offset: 0x0
	private const double TargetInterpDelaySmoothingFactor = null; //Field offset: 0x0
	private const double InputTimeDeltaHistogramDecayFraction = null; //Field offset: 0x0
	private const double InputTimeDeltaHistogramDecayTime = null; //Field offset: 0x0
	private const double InputTimeDeltaHighQuantile = null; //Field offset: 0x0
	private const double SnapshotTimeDeltaHistogramDecayFraction = null; //Field offset: 0x0
	private const double SnapshotTimeDeltaHistogramDecayTime = null; //Field offset: 0x0
	private const double RttSmoothingFactor = null; //Field offset: 0x0
	private const double SnapshotTimeDeltaHighQuantile = null; //Field offset: 0x0
	private const double FrameTimeDeltaHistogramDecayTime = null; //Field offset: 0x0
	private const double FrameTimeDeltaOutlierTest1Quantile = null; //Field offset: 0x0
	private const double FrameTimeDeltaOutlierTest1Threshold = null; //Field offset: 0x0
	private const double FrameTimeDeltaOutlierTest2Threshold = null; //Field offset: 0x0
	private const double InitialServerFeedbackJitter = null; //Field offset: 0x0
	private const double InitialRtt = null; //Field offset: 0x0
	private const double NegativeBumpThreshold = null; //Field offset: 0x0
	private const double PositiveBumpThreshold = null; //Field offset: 0x0
	private const double BumpFraction = null; //Field offset: 0x0
	private const double NegativeResetThreshold = null; //Field offset: 0x0
	private const double PositiveResetThreshold = null; //Field offset: 0x0
	private const double ResetCooldownSeconds = null; //Field offset: 0x0
	private const double Kp = null; //Field offset: 0x0
	private const double FrameTimeDeltaHistogramDecayFraction = null; //Field offset: 0x0
	private const double Ki = null; //Field offset: 0x0
	private ClientTimeProviderSettings _settings; //Field offset: 0x10
	private IFeedbackController _clockFeedback; //Field offset: 0xB0
	private double _latestInputOffset; //Field offset: 0xB8
	private double _targetInputOffset; //Field offset: 0xC0
	private double _clockTimeScaleOffset; //Field offset: 0xC8
	private IFeedbackController _delayFeedback; //Field offset: 0xD0
	private double _latestInputDelay; //Field offset: 0xD8
	private double _targetInputDelay; //Field offset: 0xE0
	private double _delayTimeScaleOffset; //Field offset: 0xE8
	private IFeedbackController _interpFeedback; //Field offset: 0xF0
	private double _latestInterpDelay; //Field offset: 0xF8
	private double _targetInterpDelay; //Field offset: 0x100
	private double _interpTimeScaleOffset; //Field offset: 0x108
	private double _inputTime; //Field offset: 0x110
	private double _simulationTime; //Field offset: 0x118
	private double _interpTime; //Field offset: 0x120
	private TimeSeries _roundTripTime; //Field offset: 0x128
	private TimeSeries _inputOffset; //Field offset: 0x130
	private TimeSeries _interpDelay; //Field offset: 0x138
	private Histogram _frameTimeDeltaHist; //Field offset: 0x140
	private ExponentialDecay _frameTimeDeltaHistDecay; //Field offset: 0x148
	private bool _frameTimeDeltaChecked; //Field offset: 0x150
	private bool _frameTimeDeltaOutliersSeen; //Field offset: 0x151
	private bool _latestSnapshotIsOutlier; //Field offset: 0x152
	private Histogram _inputRecvDeltaHist; //Field offset: 0x158
	private ExponentialDecay _inputRecvDeltaHistDecay; //Field offset: 0x160
	private Histogram _snapshotRecvDeltaHist; //Field offset: 0x168
	private ExponentialDecay _snapshotRecvDeltaHistDecay; //Field offset: 0x170
	private Timer _snapshotTimer; //Field offset: 0x178
	private TimeSeries _snapshotRecvDelta; //Field offset: 0x190
	private Tick _snapshot; //Field offset: 0x198
	private Timer _clockSyncTimer; //Field offset: 0x1A0
	private double _lastSeenServerTime; //Field offset: 0x1B8
	private double _lastSeenServerTimeScale; //Field offset: 0x1C0
	private Timer _sampleTimer; //Field offset: 0x1C8
	private Timer _resetInputTimer; //Field offset: 0x1E0
	private Timer _resetSimulationTimer; //Field offset: 0x1F8
	private Timer _resetInterpTimer; //Field offset: 0x210
	private int _inputTimeResetCount; //Field offset: 0x228
	private int _simulationTimeResetCount; //Field offset: 0x22C
	private int _interpTimeResetCount; //Field offset: 0x230
	private bool _inputTimeReset; //Field offset: 0x234
	private bool _simulationTimeReset; //Field offset: 0x235
	private bool _interpTimeReset; //Field offset: 0x236
	private readonly List<TimeProviderCallback> _resetInputTimeCallbacks; //Field offset: 0x238
	private readonly List<TimeProviderCallback> _resetSimulationTimeCallbacks; //Field offset: 0x240
	private readonly List<TimeProviderCallback> _resetInterpTimeCallbacks; //Field offset: 0x248
	private bool _isRunning; //Field offset: 0x250
	private int _playerIndex; //Field offset: 0x254
	private int _snapshotExceededFrames; //Field offset: 0x258
	private double _snapshotExceededTime; //Field offset: 0x260
	private TimeFeedback _serverFeedback; //Field offset: 0x268
	private RingBuffer<TimeAdjustment> _inputOffsetAdjust; //Field offset: 0x278
	private Tick _lastInputOffsetAdjustTick; //Field offset: 0x280
	private double _totalInputOffsetAdjust; //Field offset: 0x288
	private bool _trace; //Field offset: 0x290
	private ClientTimeTrace _timeTrace; //Field offset: 0x298

	internal ClientTimeProvider() { }

	internal ClientTimeProvider(ClientTimeProviderSettings settings) { }

	private void AddInputOffsetAdjustment(double amount) { }

	private void Configure(TimeSyncConfiguration tsc) { }

	private void Configure(SimulationRuntimeConfig src) { }

	private void FrameTimeDeltaCheck(double dt) { }

	private void FrameTimeDeltaCheckReset() { }

	private bool FrameTimeDeltaSeemsLikeAnExtremeOutlier(double dt) { }

	private void Fusion.ITimeProvider.Configure(TimeSyncConfiguration tsc) { }

	private void Fusion.ITimeProvider.Configure(SimulationRuntimeConfig src) { }

	private DebugInstant Fusion.ITimeProvider.DebugNow() { }

	private bool Fusion.ITimeProvider.IsRunning() { }

	private void Fusion.ITimeProvider.Log(FusionStatisticsManager stats) { }

	private Instant Fusion.ITimeProvider.Now() { }

	private void Fusion.ITimeProvider.OnFeedbackReceived(TimeFeedback feedback) { }

	private void Fusion.ITimeProvider.OnSnapshotReceived(double roundTripTime, Tick snapshot, Nullable<double> recvDeltaTime) { }

	private void Fusion.ITimeProvider.Reset(double roundTripTime, Tick snapshot) { }

	private void Fusion.ITimeProvider.ResetFeedback() { }

	private void Fusion.ITimeProvider.SetPlayerIndex(int index) { }

	private void Fusion.ITimeProvider.Snap() { }

	private void Fusion.ITimeProvider.StartTrace() { }

	private void Fusion.ITimeProvider.StopTrace() { }

	private void Fusion.ITimeProvider.Update(double unscaledDeltaTime) { }

	private double GetInputOffset() { }

	private double GetRtt() { }

	private double GetServerTime() { }

	private double GetSnapshotTime() { }

	private void Initialize() { }

	internal void OnReset(Clock clock, TimeProviderCallback callback) { }

	private void RecordInputPacketSample(double dt) { }

	private void RecordSnapshotPacketSample(double dt) { }

	private void RemoveInputOffsetAdjustmentsOlderThan(Tick snapshot) { }

	private void Reset(double roundTripTime, Tick snapshot, double time, double timeScale) { }

	private void ResetFeedback() { }

	private void ResetFrameStats() { }

	private void ResetInputPacketSamples() { }

	private void ResetInputTime() { }

	private void ResetInterpolationTime(bool resetMayBeCausedByFalseOutlier = null) { }

	private void ResetSimulationTime() { }

	private void ResetSnapshotPacketSamples() { }

	private void SaveInterpDelaySample(double interpDelay) { }

	private bool ShouldIgnorePacket(Tick snapshot, double time) { }

	private void Snap() { }

	private void Update(double unscaledDeltaTime) { }

	private void UpdateLatestServerSnapshot(Tick snapshot, Nullable<double> recvDeltaTime = null) { }

	private void UpdateLatestServerTime(double roundTripTime, double time, double timeScale) { }

	private void UpdateTargetInputDelay(bool snap = null) { }

	private void UpdateTargetInputOffset(bool snap = null) { }

	private void UpdateTargetInterpDelay(bool snap = null) { }

}

