namespace Fusion;

public class NetworkProjectConfig : Action<UnlinkIOSDeviceIDResult>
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
	[HideInInspector]
	public int Version; //Field offset: 0x10
	[HideInInspector]
	public string TypeId; //Field offset: 0x18
	[HideInInspector]
	public FusionHubMode HubMode; //Field offset: 0x20
	[FormerlySerializedAs("InstanceMode")]
	[Header("Scene Settings")]
	[InlineHelp]
	public PeerModes PeerMode; //Field offset: 0x24
	[DrawInline]
	[Header("Lag Compensation")]
	[InlineHelp]
	public LagCompensationSettings LagCompensation; //Field offset: 0x28
	[Header("Physics")]
	[InlineHelp]
	public bool PhysicsForecast; //Field offset: 0x30
	public bool DoNotSetForecastDisabledProxyRigidbodiesToKinematic; //Field offset: 0x31
	[Header("Miscellaneous")]
	[InlineHelp]
	[Space]
	[ToggleLeft]
	public bool EnqueueIncompleteSynchronousSpawns; //Field offset: 0x32
	[FormerlySerializedAs("InvokeRenderInBatchMode")]
	[InlineHelp]
	public InvokeRenderModes InvokeRenderMode; //Field offset: 0x34
	[InlineHelp]
	[ToggleLeft]
	public bool NetworkIdIsObjectName; //Field offset: 0x38
	[InlineHelp]
	[ToggleLeft]
	public bool HideNetworkObjectInactivityGuard; //Field offset: 0x39
	[InlineHelp]
	[ToggleLeft]
	public bool AllowClientServerModesInWebGL; //Field offset: 0x3A
	[InlineHelp]
	[ToggleLeft]
	public bool AllowMasterClientReassignRequest; //Field offset: 0x3B
	[DrawIf("AllowMasterClientReassignRequest", True, 0, 1)]
	[InlineHelp]
	public float MasterClientRequestReassignThreshold; //Field offset: 0x3C
	[InlineHelp]
	[ToggleLeft]
	public bool ClientsRecordFrameAndPacketTimingTraces; //Field offset: 0x40
	[HideInInspector]
	[InlineHelp]
	[ToggleLeft]
	public bool ClientsOnlyRollbackUpdatedObjects; //Field offset: 0x41
	public NetworkPrefabTable PrefabTable; //Field offset: 0x48
	[DrawInline]
	[Header("Simulation")]
	public SimulationConfig Simulation; //Field offset: 0x50
	[DrawInline]
	[Header("Time")]
	public TimeSyncConfiguration TimeSync; //Field offset: 0x58
	[DrawInline]
	[Header("Network")]
	public NetworkConfiguration Network; //Field offset: 0x60
	[DrawInline]
	[Header("Host Migration")]
	public HostMigrationConfig HostMigration; //Field offset: 0x68
	[DrawInline]
	[Header("Encryption")]
	public EncryptionConfig EncryptionConfig; //Field offset: 0x70
	[DrawInline]
	[Header("NetworkConditions")]
	public NetworkSimulationConfiguration NetworkConditions; //Field offset: 0x78
	[DrawInline]
	[Header("Heap")]
	public HeapConfiguration Heap; //Field offset: 0x80
	[AssemblyName(RequiresUnsafeCode = True)]
	[Header("Weaver Settings")]
	[InlineHelp]
	public string[] AssembliesToWeave; //Field offset: 0x88
	[InlineHelp]
	[ToggleLeft]
	public bool UseSerializableDictionary; //Field offset: 0x90
	[InlineHelp]
	[ToggleLeft]
	public bool NullChecksForNetworkedProperties; //Field offset: 0x91
	[InlineHelp]
	[ToggleLeft]
	public bool CheckRpcAttributeUsage; //Field offset: 0x92
	[InlineHelp]
	[ToggleLeft]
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

	[Obsolete("Use InvokeRenderMode instead")]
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

