namespace Liv.Lck;

[DefaultExecutionOrder(-1000)]
public class LckMonoBehaviourMediator : MonoBehaviour
{
	public enum ApplicationLifecycleEventType : int
	{
		Quit = null,
		Pause = null,
		Resume = null,
		HMDIdle = null,
		HMDActive = null,
	}

	public delegate LckMonitorRenderTextureSetDelegate
	{

		public LckMonitorRenderTextureSetDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(RenderTexture renderTexture, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(RenderTexture renderTexture) { }

	}

	private static readonly Queue<Action> _executionQueue; //Field offset: 0x0
	private const float DurationForHMDToBecomeIdle = null; //Field offset: 0x0
	private static LckMonoBehaviourMediator _instance; //Field offset: 0x8
	[CompilerGenerated]
	private static LckApplicationLifecycleEventDelegate OnApplicationLifecycleEvent; //Field offset: 0x10
	private float _hMDIdleTime; //Field offset: 0x20
	private Dictionary<string, Coroutine> _activeCoroutines; //Field offset: 0x28
	private bool _hMDFound; //Field offset: 0x30
	private bool _hMDWasMoving; //Field offset: 0x31
	private bool _hMDIsIdle; //Field offset: 0x32
	private InputDevice _hmd; //Field offset: 0x38

	public static event LckApplicationLifecycleEventDelegate OnApplicationLifecycleEvent
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static LckMonoBehaviourMediator Instance
	{
		 get { } //Length: 360
	}

	private static LckMonoBehaviourMediator() { }

	public LckMonoBehaviourMediator() { }

	[CompilerGenerated]
	public static void add_OnApplicationLifecycleEvent(LckApplicationLifecycleEventDelegate value) { }

	public static T AddComponentToMediator() { }

	private void Awake() { }

	public void EnqueueMainThreadAction(Action action) { }

	public static T[] FindObjectsOfComponentType() { }

	public static LckMonoBehaviourMediator get_Instance() { }

	private void HMDMountedOnHeadStateChange() { }

	private void OnApplicationPause(bool pauseStatus) { }

	private void OnApplicationQuit() { }

	private void OnDestroy() { }

	private static void ProcessExectionQueue() { }

	[CompilerGenerated]
	public static void remove_OnApplicationLifecycleEvent(LckApplicationLifecycleEventDelegate value) { }

	public static Coroutine StartCoroutine(string coroutineName, IEnumerator routine) { }

	private Coroutine StartCoroutineInternal(string coroutineName, IEnumerator routine) { }

	public static void StopAllActiveCoroutines() { }

	private void StopAllCoroutinesInternal() { }

	public static void StopCoroutineByName(string coroutineName) { }

	private void StopCoroutineInternal(string coroutineName) { }

	private void Update() { }

}

