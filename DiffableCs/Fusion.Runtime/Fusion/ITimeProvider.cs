namespace Fusion;

internal interface ITimeProvider
{

	public void Configure(SimulationRuntimeConfig src) { }

	public void Configure(TimeSyncConfiguration tsc) { }

	public DebugInstant DebugNow() { }

	public bool IsRunning() { }

	public void Log(FusionStatisticsManager stats) { }

	public Instant Now() { }

	public void OnFeedbackReceived(TimeFeedback feedback) { }

	public void OnSnapshotReceived(double roundTripTime, Tick snapshot, Nullable<double> recvDeltaTime = null) { }

	public void Reset(double roundTripTime, Tick snapshot) { }

	public void ResetFeedback() { }

	public void SetPlayerIndex(int index) { }

	public void Snap() { }

	public void StartTrace() { }

	public void StopTrace() { }

	public void Update(double unscaledDeltaTime) { }

}

