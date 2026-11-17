namespace Fusion;

internal class SimulationBehaviourUpdater
{
	[CompilerGenerated]
	private struct <>c__DisplayClass21_0
	{
		public Type type; //Field offset: 0x0

	}

	internal class BehaviourList : T
	{
		public Type Type; //Field offset: 0x10
		public int ExecutionOrder; //Field offset: 0x18
		public SimulationModes Modes; //Field offset: 0x1C
		public SimulationStages Stages; //Field offset: 0x20
		public Topologies Topologies; //Field offset: 0x24
		public BehaviourCallbackFlags Overrides; //Field offset: 0x28
		public SimulationBehaviour Head; //Field offset: 0x30
		public SimulationBehaviour Tail; //Field offset: 0x38
		public int LockCount; //Field offset: 0x40
		public List<SimulationBehaviour> PendingRemovals; //Field offset: 0x48
		public BehaviourStatisticsManager BehaviourStats; //Field offset: 0x50

		public BehaviourList() { }

		public void AddAfter(SimulationBehaviour item, SimulationBehaviour after) { }

		public void AddFirst(SimulationBehaviour item) { }

		public void AddLast(SimulationBehaviour item) { }

		private void Fusion.ILogDumpable.Dump(StringBuilder builder) { }

		public bool IsInList(SimulationBehaviour item) { }

		public void PendingRemove(SimulationBehaviour item) { }

		public void Remove(SimulationBehaviour item) { }

		public void RemoveAllPending() { }

	}

	private readonly Dictionary<Type, BehaviourList> _byTypeLookup; //Field offset: 0x10
	private readonly Dictionary<Type, ValueTuple<SimulationBehaviour[], Type[]>> _byTypeHierarchy; //Field offset: 0x18
	private readonly List<BehaviourList> _inOrderList; //Field offset: 0x20
	private readonly Dictionary<Type, List<BehaviourList>> _inOrderByInterfaceList; //Field offset: 0x28
	private readonly NetworkProjectConfig _config; //Field offset: 0x30

	private static Type[] CallbackInterfacesDefualts
	{
		 get { } //Length: 1804
	}

	public SimulationBehaviourUpdater(NetworkProjectConfig config) { }

	public void AddBehaviour(SimulationBehaviour behaviour, bool skipFirstCall) { }

	public void AddObject(NetworkRunner runner, NetworkObject obj, bool skipFirstCall, bool isInSimulation) { }

	private void AddType(Type type, SimulationBehaviourMeta meta) { }

	public void BuildTypeOrder(Type[] customCallbackInterfaces) { }

	private BehaviourList FindList(Type type) { }

	[Conditional("DEBUG")]
	public void FinishBehaviourStatisticsPendingSnapshot() { }

	private static Type[] get_CallbackInterfacesDefualts() { }

	public void GetAllSimulationBehaviours(List<SimulationBehaviour> allSb) { }

	public int GetCallbackCount(Type type) { }

	public SimulationBehaviourListScope GetCallbackHead(Type type, int index, out SimulationBehaviour head) { }

	private int GetExecutionOrder(Type type) { }

	public SimulationBehaviour[] GetTypeHeads(Type type) { }

	public void InvokeFixedUpdateNetwork(SimulationStages stage, SimulationModes mode, Topologies topology) { }

	public void InvokeRender() { }

	public void RemoveBehaviour(SimulationBehaviour behaviour) { }

	public bool TryGetBehaviourStatisticsSnapshot(Type behaviourType, out BehaviourStatisticsSnapshot behaviourStatisticsSnapshot) { }

}

