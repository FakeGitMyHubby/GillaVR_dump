namespace Photon.Realtime;

public class ConnectionHandler : MonoBehaviour
{
	public static bool AppQuits; //Field offset: 0x0
	public static bool AppPause; //Field offset: 0x1
	public static bool AppPauseRecent; //Field offset: 0x2
	public static bool AppOutOfFocus; //Field offset: 0x3
	public static bool AppOutOfFocusRecent; //Field offset: 0x4
	private static GameObject go; //Field offset: 0x8
	private RealtimeClient <Client>k__BackingField; //Field offset: 0x20
	public string Id; //Field offset: 0x28
	public bool DisconnectAfterKeepAlive; //Field offset: 0x30
	public int KeepAliveInBackground; //Field offset: 0x34
	private int <CountSendAcksOnly>k__BackingField; //Field offset: 0x38
	private bool <FallbackThreadRunning>k__BackingField; //Field offset: 0x3C
	private bool didSendAcks; //Field offset: 0x3D
	private bool didWarnAboutMissingService; //Field offset: 0x3E
	private int timeWarnAboutMissingService; //Field offset: 0x40
	private readonly Stopwatch backgroundStopwatch; //Field offset: 0x48
	private Timer stateTimer; //Field offset: 0x50

	public RealtimeClient Client
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int CountSendAcksOnly
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool FallbackThreadRunning
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public ConnectionHandler() { }

	public static ConnectionHandler BuildInstance(RealtimeClient client, string id = null) { }

	public RealtimeClient get_Client() { }

	public int get_CountSendAcksOnly() { }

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

	public void set_Client(RealtimeClient value) { }

	private void set_CountSendAcksOnly(int value) { }

	private void set_FallbackThreadRunning(bool value) { }

	protected virtual void Start() { }

	public void StartFallbackSendAckThread() { }

	private static void StaticReset() { }

	public void StopFallbackSendAckThread() { }

}

