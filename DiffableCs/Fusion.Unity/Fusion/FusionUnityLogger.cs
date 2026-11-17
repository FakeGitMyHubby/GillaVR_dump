namespace Fusion;

public class FusionUnityLogger : FusionUnityLoggerBase
{
	public bool LogActiveRunnerTick; //Field offset: 0x70
	public bool LogActiveRunnerLocalPlayer; //Field offset: 0x71

	public FusionUnityLogger(Thread mainThread, bool isDarkMode) { }

	protected override ValueTuple<string, Object> CreateMessage(in LogContext context) { }

	private bool TryAppendNetworkObjectPrefix(StringBuilder builder, NetworkObject networkObject) { }

	private bool TryAppendRunnerPrefix(StringBuilder builder, NetworkRunner runner) { }

	private bool TryAppendSimulationBehaviourPrefix(StringBuilder builder, SimulationBehaviour simulationBehaviour) { }

}

