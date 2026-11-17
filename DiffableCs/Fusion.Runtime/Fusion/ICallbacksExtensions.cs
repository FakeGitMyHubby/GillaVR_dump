namespace Fusion;

[Extension]
internal static class ICallbacksExtensions
{

	[Conditional("FUSION_UNITY")]
	[Extension]
	public static void InvokeOnInput(ICallbacks callbacks, SimulationInput input) { }

	[Conditional("FUSION_UNITY")]
	[Extension]
	public static void InvokeOnInputMissing(ICallbacks callbacks, SimulationInput input) { }

}

