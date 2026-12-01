namespace Fusion;

public class NetworkProjectConfig : T
{
	public enum FusionHubMode : int
	{
		None = null,
		Beginner = null,
		Advanced = null,
	}

	public class ObjectPlayerEvent
	{

		public ObjectPlayerEvent() { }

	}

	public enum PeerModes : int
	{
		Single = null,
		Multiple = null,
	}

	public enum ReplicationFeatures : int
	{
		None = null,
		InterestManagement = null,
	}

	public const string DefaultResourceName = null; //Field offset: 0x0
	public const string CurrentTypeId = null; //Field offset: 0x0
	public const int CurrentVersion = null; //Field offset: 0x0
	public int Version; //Field offset: 0x10
	public string TypeId; //Field offset: 0x18
	public FusionHubMode HubMode; //Field offset: 0x20
	public PeerModes PeerMode; //Field offset: 0x24
	public LagCompensationSettings LagCompensation; //Field offset: 0x28
	public bool PhysicsForecast; //Field offset: 0x30
	public bool DoNotSetForecastDisabledProxyRigidbodiesToKinematic; //Field offset: 0x31
	public bool EnqueueIncompleteSynchronousSpawns; //Field offset: 0x32
	public InvokeRenderModes InvokeRenderMode; //Field offset: 0x34
	public bool NetworkIdIsObjectName; //Field offset: 0x38
	public bool HideNetworkObjectInactivityGuard; //Field offset: 0x39
	public bool AllowClientServerModesInWebGL; //Field offset: 0x3A
	public bool AllowMasterClientReassignRequest; //Field offset: 0x3B
	public float MasterClientRequestReassignThreshold; //Field offset: 0x3C
	public bool ClientsRecordFrameAndPacketTimingTraces; //Field offset: 0x40
	public bool ClientsOnlyRollbackUpdatedObjects; //Field offset: 0x41
	public NetworkPrefabTable PrefabTable; //Field offset: 0x48
	public SimulationConfig Simulation; //Field offset: 0x50
	public TimeSyncConfiguration TimeSync; //Field offset: 0x58
	public NetworkConfiguration Network; //Field offset: 0x60
	public HostMigrationConfig HostMigration; //Field offset: 0x68
	public EncryptionConfig EncryptionConfig; //Field offset: 0x70
	public NetworkSimulationConfiguration NetworkConditions; //Field offset: 0x78
	public HeapConfiguration Heap; //Field offset: 0x80
	public string[] AssembliesToWeave; //Field offset: 0x88
	public bool UseSerializableDictionary; //Field offset: 0x90
	public bool NullChecksForNetworkedProperties; //Field offset: 0x91
	public bool CheckRpcAttributeUsage; //Field offset: 0x92
	public bool CheckNetworkedPropertiesBeingEmpty; //Field offset: 0x93
	internal readonly Dictionary<Type, int> ExecutionOrderOverrides; //Field offset: 0x98

	public static ValueTuple<BuildTypes, FileVersionInfo> FusionVersionInfo
	{
		 get { } //Length: 352
	}

	public static NetworkProjectConfig Global
	{
		 get { } //Length: 28
	}

	public bool InvokeRenderInBatchMode
	{
		 get { } //Length: 20
	}

	public NetworkProjectConfig() { }

	internal NetworkProjectConfig Copy() { }

	public static NetworkProjectConfig Deserialize(string data) { }

	public static ValueTuple<BuildTypes, FileVersionInfo> get_FusionVersionInfo() { }

	public static NetworkProjectConfig get_Global() { }

	public bool get_InvokeRenderInBatchMode() { }

	public Nullable<int> GetExecutionOrder(Type type) { }

	internal NetworkProjectConfig Init(int globalSize, Nullable<int> playerCountOverride, Nullable<int> inputWordCount) { }

	public void SanityCheck() { }

	public static string Serialize(NetworkProjectConfig config) { }

	internal static string SerializeMinimal(NetworkProjectConfig config) { }

	public override string ToString() { }

	public static void UnloadGlobal() { }

}

