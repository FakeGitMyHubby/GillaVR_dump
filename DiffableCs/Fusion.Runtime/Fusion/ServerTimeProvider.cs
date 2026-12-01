namespace Fusion;

internal class ServerTimeProvider : InputFeatureUsage<InputTrackingState>
{
	private ServerTimeProviderSettings _settings; //Field offset: 0x10
	private double _time; //Field offset: 0x28

	internal ServerTimeProvider() { }

	internal ServerTimeProvider(ServerTimeProviderSettings settings) { }

	private void Fusion.ITimeProvider.Configure(SimulationRuntimeConfig src) { }

	private void Fusion.ITimeProvider.Configure(TimeSyncConfiguration tsc) { }

	private DebugInstant Fusion.ITimeProvider.DebugNow() { }

	private bool Fusion.ITimeProvider.IsRunning() { }

	private void Fusion.ITimeProvider.Log(FusionStatisticsManager stats) { }

	private Instant Fusion.ITimeProvider.Now() { }

	private void Fusion.ITimeProvider.OnFeedbackReceived(TimeFeedback feedback) { }

	private void Fusion.ITimeProvider.OnSnapshotReceived(double roundTripTime, Tick snapshot, Nullable<double> snapshotDeltaTime) { }

	private void Fusion.ITimeProvider.Reset(double roundTripTime, Tick snapshot) { }

	private void Fusion.ITimeProvider.ResetFeedback() { }

	private void Fusion.ITimeProvider.SetPlayerIndex(int index) { }

	private void Fusion.ITimeProvider.Snap() { }

	private void Fusion.ITimeProvider.StartTrace() { }

	private void Fusion.ITimeProvider.StopTrace() { }

	private void Fusion.ITimeProvider.Update(double unscaledDeltaTime) { }

	private void Reset(Tick snapshot) { }

	private void Update(double unscaledDeltaTime) { }

}

