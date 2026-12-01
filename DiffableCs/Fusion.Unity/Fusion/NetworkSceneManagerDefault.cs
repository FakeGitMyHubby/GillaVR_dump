namespace Fusion;

public class NetworkSceneManagerDefault : Behaviour, List<GroupRole>
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair<Scene, NetworkSceneManagerDefault>, Scene> <>9__25_1; //Field offset: 0x8
		public static Predicate<NetworkObject> <>9__42_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <OnSceneLoaded>b__42_0(NetworkObject x) { }

		internal Scene <Shutdown>b__25_1(KeyValuePair<Scene, NetworkSceneManagerDefault> x) { }

	}

	private sealed class <LoadSceneCoroutine>d__40 : T, List<GooglePlayGamesPlayFabIdPair>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NetworkSceneManagerDefault <>4__this; //Field offset: 0x20
		public SceneRef sceneRef; //Field offset: 0x28
		public NetworkLoadSceneParameters sceneParams; //Field offset: 0x2C
		private Scene <scene>5__2; //Field offset: 0x30
		private LoadingScope <>7__wrap2; //Field offset: 0x38
		private LocalPhysicsMode <localPhysicsMode>5__4; //Field offset: 0x40
		private LoadSceneMode <loadSceneMode>5__5; //Field offset: 0x44
		private Enumerator<MultiPeerSceneRoot> <>7__wrap5; //Field offset: 0x48
		private MultiPeerSceneRoot <root>5__7; //Field offset: 0x60
		private Scene <candidate>5__8; //Field offset: 0x68
		private int <i>5__9; //Field offset: 0x70
		private AsyncOperation <op>5__10; //Field offset: 0x78

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <LoadSceneCoroutine>d__40(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <OnSceneLoaded>d__42 : List<GooglePlayProductPurchase>, T, List<Graphic>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Scene scene; //Field offset: 0x20
		public NetworkSceneManagerDefault <>4__this; //Field offset: 0x28
		public SceneRef sceneRef; //Field offset: 0x30
		public NetworkLoadSceneParameters sceneParams; //Field offset: 0x34

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <OnSceneLoaded>d__42(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <StartWithMppmVirtualInstance>d__60 : List<GlyphRect>, T, List<GlyphRect>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FusionBootstrap <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <StartWithMppmVirtualInstance>d__60(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	protected struct LoadingScope : List<GooglePlayFabIdPair>
	{
		private readonly NetworkSceneManagerDefault _manager; //Field offset: 0x0

		public LoadingScope(NetworkSceneManagerDefault manager) { }

		public void Dispose() { }

	}

	protected sealed class MultiPeerSceneRoot : MonoBehaviour
	{
		public SceneRef SceneRef; //Field offset: 0x20
		public string ScenePath; //Field offset: 0x28
		public ulong SceneHandle; //Field offset: 0x30
		public Scene Scene; //Field offset: 0x38

		public MultiPeerSceneRoot() { }

	}

	private static Dictionary<Scene, NetworkSceneManagerDefault> _allOwnedScenes; //Field offset: 0x0
	public bool IsSceneTakeOverEnabled; //Field offset: 0x20
	public bool LogSceneLoadErrors; //Field offset: 0x21
	private List<MultiPeerSceneRoot> _multiPeerSceneRoots; //Field offset: 0x28
	private MultiPeerSceneRoot _multiPeerActiveRoot; //Field offset: 0x30
	private List<ICoroutine> _runningCoroutines; //Field offset: 0x38
	private Scene _tempUnloadScene; //Field offset: 0x40
	private Scene <MultiPeerScene>k__BackingField; //Field offset: 0x48
	private Transform <MultiPeerDontDestroyOnLoadRoot>k__BackingField; //Field offset: 0x50
	private NetworkRunner <Runner>k__BackingField; //Field offset: 0x58
	private bool _isLoading; //Field offset: 0x60

	public virtual bool IsBusy
	{
		 get { } //Length: 108
	}

	private bool IsMultiplePeer
	{
		 get { } //Length: 44
	}

	public virtual Scene MainRunnerScene
	{
		 get { } //Length: 112
	}

	public Transform MultiPeerDontDestroyOnLoadRoot
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Scene MultiPeerScene
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public NetworkRunner Runner
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public NetworkSceneManagerDefault() { }

	private bool <Shutdown>b__25_0(KeyValuePair<Scene, NetworkSceneManagerDefault> x) { }

	private void <StartTracedCoroutine>b__46_0(IAsyncOperation x) { }

	private static void ClearStatics() { }

	private void DestroyAllRuntimeSpawnedObjectsInScene(Scene scene, SceneRef sceneRef) { }

	private NetworkSceneAsyncOp FailOp(SceneRef sceneRef, Exception exception) { }

	private Scene FindSceneToTakeOver(SceneRef sceneRef) { }

	public virtual bool get_IsBusy() { }

	private bool get_IsMultiplePeer() { }

	public virtual Scene get_MainRunnerScene() { }

	public Transform get_MultiPeerDontDestroyOnLoadRoot() { }

	public Scene get_MultiPeerScene() { }

	public NetworkRunner get_Runner() { }

	public SceneRef GetSceneRef(GameObject gameObject) { }

	public virtual SceneRef GetSceneRef(string sceneNameOrPath) { }

	public virtual void Initialize(NetworkRunner runner) { }

	public virtual bool IsRunnerScene(Scene scene) { }

	public virtual NetworkSceneAsyncOp LoadScene(SceneRef sceneRef, NetworkLoadSceneParameters parameters) { }

	protected virtual IEnumerator LoadSceneCoroutine(SceneRef sceneRef, NetworkLoadSceneParameters sceneParams) { }

	public virtual void MakeDontDestroyOnLoad(GameObject obj) { }

	protected LoadingScope MakeLoadingScope() { }

	protected void MarkSceneAsOwned(SceneRef sceneRef, Scene scene) { }

	public bool MoveGameObjectToScene(GameObject gameObject, SceneRef sceneRef) { }

	protected virtual void OnLoadSceneProgress(SceneRef sceneRef, float progress) { }

	public virtual bool OnSceneInfoChanged(NetworkSceneInfo sceneInfo, NetworkSceneInfoChangeSource changeSource) { }

	protected virtual IEnumerator OnSceneLoaded(SceneRef sceneRef, Scene scene, NetworkLoadSceneParameters sceneParams) { }

	private static void OnSceneUnloaded(Scene s) { }

	private void set_MultiPeerDontDestroyOnLoadRoot(Transform value) { }

	private void set_MultiPeerScene(Scene value) { }

	private void set_Runner(NetworkRunner value) { }

	public virtual void Shutdown() { }

	private ICoroutine StartTracedCoroutine(IEnumerator inner) { }

	public virtual bool TryGetPhysicsScene2D(out PhysicsScene2D scene2D) { }

	public virtual bool TryGetPhysicsScene3D(out PhysicsScene scene3D) { }

	public virtual NetworkSceneAsyncOp UnloadScene(SceneRef sceneRef) { }

	protected virtual IEnumerator UnloadSceneCoroutine(SceneRef sceneRef) { }

}

