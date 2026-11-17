namespace Fusion;

internal class NetworkTypesMeta
{
	[CompilerGenerated]
	private struct <>c__DisplayClass16_0
	{
		public HashSet<uint> partialInvokers; //Field offset: 0x0
		public Dictionary<uint, ValueTuple<MethodInfo, NetworkRpcWeavedInvokerAttribute>> invokers; //Field offset: 0x8
		public Dictionary<uint, RpcAttribute> rpcs; //Field offset: 0x10

	}

	[IsReadOnly]
	internal struct AnimatorData
	{
		public readonly int Param32Count; //Field offset: 0x0
		public readonly int ParamBoolCount; //Field offset: 0x4
		public readonly AnimatorControllerParameter[] Parameters; //Field offset: 0x8
		public readonly int ParameterCount; //Field offset: 0x10
		public readonly int[] ParameterHashes; //Field offset: 0x18
		public readonly int LayerCount; //Field offset: 0x20
		public readonly int SyncedLayerCount; //Field offset: 0x24
		public readonly int ParamBoolsWordCount; //Field offset: 0x28
		public readonly int ParamBoolsPtrOffset; //Field offset: 0x2C
		public readonly int WordCount; //Field offset: 0x30
		public readonly int[] PrevBoolsBitmask; //Field offset: 0x38

		public AnimatorData(Animator animator, AnimatorSyncSettings syncSettings) { }

		public static int GetWordCount(AnimatorSyncSettings syncSettings, AnimatorControllerParameter[] parameters, int[] parameterHashes, int layerCount, out int param32Count, out int paramBoolCount, out int syncedLayerCount, out int wordsUsedForBools) { }

	}

	private class GenericRpcInvoker
	{
		[CompilerGenerated]
		[DebuggerBrowsable(0)]
		private MethodInfo <method>P; //Field offset: 0x10
		private Dictionary<Type, RpcInvokeDelegate> Cache; //Field offset: 0x18

		public GenericRpcInvoker(MethodInfo method) { }

		public void Invoke(in RpcInvokeContext context) { }

	}

	private static class InstanceHolder
	{
		public static readonly NetworkTypesMeta Instance; //Field offset: 0x0

		private static InstanceHolder() { }

	}

	public readonly Dictionary<Type, SimulationBehaviourMeta> Behaviours; //Field offset: 0x10
	public readonly SortedList<uint, RpcMeta> Rpcs; //Field offset: 0x18
	public readonly Dictionary<Type, NetworkStructMeta> Structs; //Field offset: 0x20
	public readonly SortedList<uint, NetworkInputMeta> Inputs; //Field offset: 0x28

	public static NetworkTypesMeta Instance
	{
		 get { } //Length: 88
	}

	public NetworkTypesMeta() { }

	[CompilerGenerated]
	internal static int <AddStruct>g__GetWordCount|21_0(Type t, ref <>c__DisplayClass21_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static void <CreateFromLoadedAssemblies>g__AddRpcs|16_0(Type type, NetworkTypesMeta meta, ref <>c__DisplayClass16_0 unnamed_param_2) { }

	public void AddBehaviour(Type type) { }

	public void AddInput(Type type) { }

	[Conditional("FUSION_UNITY")]
	public void AddStruct(Type type) { }

	public static NetworkTypesMeta CreateFromLoadedAssemblies() { }

	public static NetworkTypesMeta get_Instance() { }

	private static NetworkBehaviourWeavedAttribute GetInheritedWeavedAttribute(Type type) { }

	public int GetMaxInputWordCount() { }

	public int GetStructWordCount() { }

	public int GetStructWordCount(Type type) { }

	public bool TryGetBehaviourMeta(Type type, out SimulationBehaviourMeta meta) { }

	public bool TryGetInputType(int key, out Type type) { }

	public bool TryGetInputTypeKey(Type type, out int key) { }

	public bool TryGetInputWordCount(Type type, out int wordCount) { }

	public bool TryGetPropertyMeta(Type behaviourType, string propertyName, out NetworkPropertyMeta propertyMeta) { }

	public bool TryGetRpcMeta(uint key, out RpcMeta meta) { }

}

