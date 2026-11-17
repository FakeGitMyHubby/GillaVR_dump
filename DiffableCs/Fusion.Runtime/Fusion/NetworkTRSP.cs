namespace Fusion;

[DisallowMultipleComponent]
[HelpURL("https://doc.photonengine.com/fusion/v2/manual/sync-components/network-trsp")]
[NetworkBehaviourWeaved(14)]
public abstract class NetworkTRSP : NetworkBehaviour
{
	private PlayerRef _previousRenderStateAuth; //Field offset: 0x68
	private Nullable<Vector3> _stateAuthorityChangePositionError; //Field offset: 0x6C
	private Nullable<Quaternion> _stateAuthorityChangeRotationError; //Field offset: 0x7C
	[InlineHelp]
	[SerializeField]
	private float _stateAuthorityChangeErrorCorrectionDelta; //Field offset: 0x90
	protected Tick reenabledTick; //Field offset: 0x94

	public NetworkTRSPData Data
	{
		 get { } //Length: 148
	}

	public bool IsMainTRSP
	{
		 get { } //Length: 36
	}

	protected NetworkTRSPData State
	{
		 get { } //Length: 76
	}

	protected NetworkTRSP() { }

	public NetworkTRSPData get_Data() { }

	public bool get_IsMainTRSP() { }

	protected NetworkTRSPData get_State() { }

	protected internal virtual void OnEnable() { }

	protected static void Render(NetworkTRSP behaviour, Transform transform, bool syncScale, bool syncParent, bool local, ref Tick initial) { }

	internal static bool Render(NetworkTRSP behaviour, Transform transform, bool syncScale, bool syncParent, bool local, bool checkForecastKinematic, ref Tick initial) { }

	protected static void ResolveAOIOverride(NetworkTRSP behaviour, Transform parent) { }

	public virtual void SetAreaOfInterestOverride(NetworkObject obj) { }

	protected static void SetParentTransform(NetworkTRSP behaviour, Transform transform, NetworkBehaviourId parentId) { }

	protected static void Teleport(NetworkTRSP behaviour, Transform transform, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null) { }

}

