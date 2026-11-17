namespace Photon.Realtime;

public class ConnectionHandler : MonoBehaviour
{
	public static bool AppQuits; //Field offset: 0x0
	public static bool AppPause; //Field offset: 0x1
	public static bool AppPauseRecent; //Field offset: 0x2
	public static bool AppOutOfFocus; //Field offset: 0x3
	public static bool AppOutOfFocusRecent; //Field offset: 0x4
	private static GameObject go; //Field offset: 0x8
	[CompilerGenerated]
	private RealtimeClient <Client>k__BackingField; //Field offset: 0x20
	public string Id; //Field offset: 0x28
	[Obsolete("After the KeepAliveInBackground, the client will always properly disconnect with DisconnectCause.ClientServiceInactivity.")]
	public bool DisconnectAfterKeepAlive; //Field offset: 0x30
	public int KeepAliveInBackground; //Field offset: 0x34
	[CompilerGenerated]
	private int <CountSendAcksOnly>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <FallbackThreadRunning>k__BackingField; //Field offset: 0x3C
	private bool didSendAcks; //Field offset: 0x3D
	private bool didWarnAboutMissingService; //Field offset: 0x3E
	private int timeWarnAboutMissingService; //Field offset: 0x40
	private readonly Stopwatch backgroundStopwatch; //Field offset: 0x48
	private Timer stateTimer; //Field offset: 0x50

	public RealtimeClient Client
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int CountSendAcksOnly
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool FallbackThreadRunning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ConnectionHandler() { }

	public static ConnectionHandler BuildInstance(RealtimeClient client, string id = null) { }

	[CompilerGenerated]
	public RealtimeClient get_Client() { }

	[CompilerGenerated]
	public int get_CountSendAcksOnly() { }

	[CompilerGenerated]
	public bool get_FallbackThreadRunning() { }

	public static bool IsNetworkReachableUnity() { }

	public void OnApplicationFocus(bool focus) { }

	public void OnApplicationPause(bool pause) { }

	protected void OnApplicationQuit() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void RealtimeFallback(object state = null) { }

	public void RealtimeFallbackInvoke() { }

	public void RemoveInstance() { }

	private void ResetAppOutOfFocusRecent() { }

	private void ResetAppPauseRecent() { }

	[CompilerGenerated]
	public void set_Client(RealtimeClient value) { }

	[CompilerGenerated]
	private void set_CountSendAcksOnly(int value) { }

	[CompilerGenerated]
	private void set_FallbackThreadRunning(bool value) { }

	protected virtual void Start() { }

	public void StartFallbackSendAckThread() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void StaticReset() { }

	public void StopFallbackSendAckThread() { }

}

