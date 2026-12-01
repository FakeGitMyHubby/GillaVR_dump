namespace Fusion;

public static class NetworkRunnerVisibilityExtensions
{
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

	public static void AddVisibilityNodes(NetworkRunner runner, GameObject go) { }

	private static void CollectBehavioursAndAddNodes(GameObject go, NetworkRunner runner, List<RunnerVisibilityLink> existingNodes) { }

	public static void DisableVisibilityExtension(NetworkRunner runner) { }

	public static void EnableVisibilityExtension(NetworkRunner runner) { }

	private static RunnerVisibility GetVisibilityInfo(NetworkRunner runner) { }

	private static LinkedList<RunnerVisibilityLink> GetVisibilityNodes(NetworkRunner runner) { }

	public static bool GetVisible(NetworkRunner runner) { }

	public static bool HasVisibilityEnabled(NetworkRunner runner) { }

	internal static bool IsRecognizedByRunnerVisibility(Type type) { }

	internal static void RefreshCommonObjectVisibilities() { }

	private static void RefreshRunnerVisibility(NetworkRunner runner, bool refreshCommonObjects = null) { }

	private static void RegisterNode(RunnerVisibilityLink link, NetworkRunner runner, Component comp) { }

	private static void ResetAllSimulationStatics() { }

	private static void ResetStaticFields() { }

	internal static void ResetStatics() { }

	public static void RetryRefreshCommonLinks() { }

	public static void SetVisible(NetworkRunner runner, bool isVisibile) { }

	public static void UnregisterNode(RunnerVisibilityLink link) { }

}

