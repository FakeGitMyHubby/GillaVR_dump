namespace Fusion;

[DisallowMultipleComponent]
[HelpURL("https://doc.photonengine.com/fusion/v2/manual/sync-components/network-transform")]
[NetworkBehaviourWeaved(21)]
public sealed class NetworkTransform : NetworkTRSP, Action<InsightsGetDetailsResponse>, T, Action<int>, T, Action<int>, T, Action<int>, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Type, bool> <>9__9_0; //Field offset: 0x8
		public static Comparison<BehaviourList> <>9__9_1; //Field offset: 0x10
		public static Func<KeyValuePair<Type, BehaviourList>, string> <>9__20_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <BuildTypeOrder>b__9_0(Type x) { }

		internal int <BuildTypeOrder>b__9_1(BehaviourList a, BehaviourList b) { }

		internal string <FindList>b__20_0(KeyValuePair<Type, BehaviourList> x) { }

	}

	public delegate ApplyCorrectionDelegate
	{

		public ApplyCorrectionDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(NetworkTransform networkTransform, float physicsDt, float physicsFps, AbstractPhysicsBody physicsBody, float timeSinceLastOnCollisionEnter, ref KinematicSnapshot localSnapshot, ref KinematicSnapshot remoteSnapshot, ref KinematicSnapshot extrapolatedSnapshot, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(ref KinematicSnapshot localSnapshot, ref KinematicSnapshot remoteSnapshot, ref KinematicSnapshot extrapolatedSnapshot, IAsyncResult result) { }

		public virtual void Invoke(NetworkTransform networkTransform, float physicsDt, float physicsFps, AbstractPhysicsBody physicsBody, float timeSinceLastOnCollisionEnter, ref KinematicSnapshot localSnapshot, ref KinematicSnapshot remoteSnapshot, ref KinematicSnapshot extrapolatedSnapshot) { }

	}

	public delegate CustomForecastDelegate
	{

		public CustomForecastDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(NetworkTransform networkTransform, float physicsDt, AbstractPhysicsBody physicsBody, float ticksToExtrapolate, ref KinematicSnapshot localSnapshot, ref KinematicSnapshot remoteSnapshot, out KinematicSnapshot extrapolatedSnapshot, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(ref KinematicSnapshot localSnapshot, ref KinematicSnapshot remoteSnapshot, out KinematicSnapshot extrapolatedSnapshot, IAsyncResult result) { }

		public virtual void Invoke(NetworkTransform networkTransform, float physicsDt, AbstractPhysicsBody physicsBody, float ticksToExtrapolate, ref KinematicSnapshot localSnapshot, ref KinematicSnapshot remoteSnapshot, out KinematicSnapshot extrapolatedSnapshot) { }

	}

	internal enum ForecastDisabledKinematicAction : int
	{
		None = null,
		Force = null,
		Restore = null,
	}

	[Flags]
	public enum NetworkTransformFlags : int
	{
		None = null,
		DisableSharedModeInterpolation = null,
	}

	[InlineHelp]
	[SerializeField]
	public bool SyncScale; //Field offset: 0x98
	[InlineHelp]
	[SerializeField]
	public bool SyncParent; //Field offset: 0x99
	private Tick _initial; //Field offset: 0x9A
	private Transform _transform; //Field offset: 0xA0
	private bool _simulation; //Field offset: 0xA8
	private bool _aoiEnabled; //Field offset: 0xA9
	private bool _aoiAutoUpdateOriginal; //Field offset: 0xAA
	[InlineHelp]
	[SerializeField]
	private bool _autoAOIOverride; //Field offset: 0xAB
	[InlineHelp]
	[SerializeField]
	public NetworkTransformFlags ConfigFlags; //Field offset: 0xAC
	private bool _render; //Field offset: 0xB0
	private Vector3 _renderPosition; //Field offset: 0xB4
	private Vector3 _renderScale; //Field offset: 0xC0
	private Quaternion _renderRotation; //Field offset: 0xCC
	private Transform _renderParent; //Field offset: 0xE0
	public CustomForecastDelegate CustomForecast; //Field offset: 0xE8
	public ApplyCorrectionDelegate CustomApplyCorrection; //Field offset: 0xF0
	public CustomErrorDetectionDelegate CustomErrorDetection; //Field offset: 0xF8
	private AbstractPhysicsBody _physicsBody; //Field offset: 0x100
	private bool _forecastDisabledKinematicForced; //Field offset: 0x108
	private bool _kinematicBeforeForecastDisabledForce; //Field offset: 0x109
	private int _previousTeleportKey; //Field offset: 0x10C
	[HideInInspector]
	public PhysicsSettings PhysicsSettings; //Field offset: 0x110
	private NetworkTRSPData _remoteTRSPData; //Field offset: 0x168
	private NetworkPhysicsData _remotePhysicsData; //Field offset: 0x1A0
	private BodyInterpolation _previousInterpolation; //Field offset: 0x1BC
	private Vector3 _physicsBodyLinearVelocity; //Field offset: 0x1C0
	private Vector3 _remotePosition; //Field offset: 0x1CC
	private Quaternion _remoteRotation; //Field offset: 0x1D8
	private Quaternion _extrapolatedRotation; //Field offset: 0x1E8
	private bool _hasRemoteData; //Field offset: 0x1F8
	private Vector3 _extrapolatedPosition; //Field offset: 0x1FC
	private Vector3 _previousExtrapolatedPosition; //Field offset: 0x208
	private Vector3 _position; //Field offset: 0x214
	private Vector3 _previousPosition; //Field offset: 0x220
	private float _timeSinceLastImpactfulCollision; //Field offset: 0x22C
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private Vector3 <PositionError>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private Vector3 <PreviousPositionError>k__BackingField; //Field offset: 0x23C
	private float _accruedErrorTime; //Field offset: 0x248
	private float _accruedRemoteSleepIgnoreTime; //Field offset: 0x24C
	private bool _isColliding; //Field offset: 0x250
	private bool _sleepNextUpdate; //Field offset: 0x251
	private bool _firstExecution; //Field offset: 0x252
	private float _physicsFps; //Field offset: 0x254
	public NetworkTransformTrace CurrentTrace; //Field offset: 0x258

	public bool AutoUpdateAreaOfInterestOverride
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public bool HasForecastEnabled
	{
		 get { } //Length: 56
	}

	public bool HasPhysicsBody
	{
		 get { } //Length: 28
	}

	public AbstractPhysicsBody PhysicsBody
	{
		 get { } //Length: 56
	}

	public NetworkPhysicsData PhysicsData
	{
		 get { } //Length: 136
	}

	private NetworkPhysicsData PhysicsState
	{
		 get { } //Length: 76
	}

	public Vector3 PositionError
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public Vector3 PreviousPositionError
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		private set { } //Length: 16
	}

	private NetworkPhysicsData RemotePhysicsData
	{
		 get { } //Length: 120
	}

	private NetworkTRSPData RemoteTRSPData
	{
		 get { } //Length: 120
	}

	public NetworkTransform() { }

	private void Awake() { }

	private bool CanInterpolate() { }

	internal static bool CanInterpolateCheckForecastAndBody(bool hasForecastEnabled, bool hasPhysicsBody, bool isKinematic, bool hasStateAuthority) { }

	internal static bool CanInterpolateCheckModeAndDisabled(SimulationModes simulationMode, bool disableSharedModeInterpolation, Topologies topology, bool hasStateAuthority, GameMode gameMode) { }

	private void CheckIfImpactfulAndSwitchToLocalPhysics(Vector3 relativeVelocity, Vector3 collisionNormal) { }

	private float ComputeTicksToExtrapolate() { }

	private void CopyToBuffer(bool onSpawn) { }

	private void CopyToEngine(bool allowUpdateTransform) { }

	private void CopyToLocalSnapshot(out KinematicSnapshot localSnapshot) { }

	private void CopyToRemoteSnapshot(out KinematicSnapshot remoteSnapshot) { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	internal ValueTuple<bool, bool> DetectError(float physicsDt, ref KinematicSnapshot localSnapshot, ref KinematicSnapshot extrapolatedSnapshot) { }

	private void FixedUpdate() { }

	private void Fusion.IAfterAllTicks.AfterAllTicks(bool resimulation, int tickCount) { }

	private void Fusion.IAfterClientPredictionReset.AfterClientPredictionReset() { }

	private void Fusion.IBeforeAllTicks.BeforeAllTicks(bool resimulation, int tickCount) { }

	private void Fusion.IBeforeCopyPreviousState.BeforeCopyPreviousState() { }

	private void Fusion.ISimulationEnter.SimulationEnter() { }

	private void Fusion.ISimulationExit.SimulationExit() { }

	public bool get_AutoUpdateAreaOfInterestOverride() { }

	public bool get_HasForecastEnabled() { }

	public bool get_HasPhysicsBody() { }

	public AbstractPhysicsBody get_PhysicsBody() { }

	public NetworkPhysicsData get_PhysicsData() { }

	private NetworkPhysicsData get_PhysicsState() { }

	[CompilerGenerated]
	public Vector3 get_PositionError() { }

	[CompilerGenerated]
	public Vector3 get_PreviousPositionError() { }

	private NetworkPhysicsData get_RemotePhysicsData() { }

	private NetworkTRSPData get_RemoteTRSPData() { }

	internal static ForecastDisabledKinematicAction GetForecastDisabledKinematicAction(bool isInSimulation, bool kinematicHasBeenForced, bool hasForecastEnabled, bool setForecastDisabledProxyRigidbodiesToKinematic) { }

	public bool IsTraceEnabled() { }

	private void OnCollisionEnter(Collision other) { }

	private void OnCollisionEnter2D(Collision2D other) { }

	private void OnCollisionStay(Collision other) { }

	private void OnCollisionStay2D(Collision2D other) { }

	private void OnDrawGizmos() { }

	protected internal override void OnEnable() { }

	private void PhysicsDrawGizmos() { }

	public void PhysicsInit() { }

	private bool PhysicsOverrideCopyToBuffer(bool onSpawn) { }

	private bool PhysicsOverrideCopyToEngine() { }

	private bool PhysicsOverrideTeleport(Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null) { }

	private void PhysicsSpawned() { }

	[Conditional("DEBUG")]
	internal void RecordCollisionEnter(float relativeVelocity, float impactAlignment) { }

	[Conditional("DEBUG")]
	internal void RecordForecastData(Vector3 previousVelocity, Vector3 newVelocity, Vector3 desiredVelocity, float lerpAlpha) { }

	[Conditional("DEBUG")]
	internal void RecordStallHeuristicData(float errorSimilarity, float correctionProgress) { }

	[Conditional("DEBUG")]
	internal void RecordStallScoreAndProgress(float stallScore, float stallProgress) { }

	public override void Render() { }

	public void set_AutoUpdateAreaOfInterestOverride(bool value) { }

	[CompilerGenerated]
	private void set_PositionError(Vector3 value) { }

	[CompilerGenerated]
	private void set_PreviousPositionError(Vector3 value) { }

	public override void SetAreaOfInterestOverride(NetworkObject obj) { }

	[Conditional("DEBUG")]
	public void SetTraceEnabled(bool enabled) { }

	public override void Spawned() { }

	public void Teleport(Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null) { }

	public bool TriggerLocalOverridesExtrapolated(bool force = null) { }

	private void UndoForecastDisabledKinematicOverride() { }

	private void UpdateForecastDisabledKinematicOverride() { }

}

