namespace Fusion;

[Extension]
public static class NetworkRunnerVisibilityExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<NetworkObject> <>9__11_0; //Field offset: 0x8
		public static Predicate<SimulationBehaviour> <>9__11_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <Bake>b__11_0(NetworkObject x) { }

		internal bool <Bake>b__11_1(SimulationBehaviour x) { }

	}

	private static readonly string[] RecognizedBehaviourNames; //Field offset: 0x0
	private static readonly Type[] RecognizedBehaviourTypes; //Field offset: 0x8
	private static readonly Dictionary<NetworkRunner, RunnerVisibility> DictionaryLookup; //Field offset: 0x10
	private static bool _commonLinksWithMissingInputAuthNeedRefresh; //Field offset: 0x18
	private static readonly Dictionary<string, List<RunnerVisibilityLink>> CommonObjectLookup; //Field offset: 0x20

	private static NetworkRunnerVisibilityExtensions() { }

	private static void AddNodeToCommonLookup(RunnerVisibilityLink link) { }

	[Extension]
	public static void AddVisibilityNodes(NetworkRunner runner, GameObject go) { }

	private static void CollectBehavioursAndAddNodes(GameObject go, NetworkRunner runner, List<RunnerVisibilityLink> existingNodes) { }

	[Extension]
	public static void DisableVisibilityExtension(NetworkRunner runner) { }

	[Extension]
	public static void EnableVisibilityExtension(NetworkRunner runner) { }

	[Extension]
	private static RunnerVisibility GetVisibilityInfo(NetworkRunner runner) { }

	[Extension]
	private static LinkedList<RunnerVisibilityLink> GetVisibilityNodes(NetworkRunner runner) { }

	[Extension]
	public static bool GetVisible(NetworkRunner runner) { }

	[Extension]
	public static bool HasVisibilityEnabled(NetworkRunner runner) { }

	[Extension]
	internal static bool IsRecognizedByRunnerVisibility(Type type) { }

	internal static void RefreshCommonObjectVisibilities() { }

	private static void RefreshRunnerVisibility(NetworkRunner runner, bool refreshCommonObjects = null) { }

	private static void RegisterNode(RunnerVisibilityLink link, NetworkRunner runner, Component comp) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetAllSimulationStatics() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStaticFields() { }

	internal static void ResetStatics() { }

	public static void RetryRefreshCommonLinks() { }

	[Extension]
	public static void SetVisible(NetworkRunner runner, bool isVisibile) { }

	[Extension]
	public static void UnregisterNode(RunnerVisibilityLink link) { }

}

