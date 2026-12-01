namespace Fusion;

public sealed class RunnerVisibilityLink : MonoBehaviour
{
	private sealed class <UnloadSceneCoroutine>d__41 : T, List<GroupApplication>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NetworkSceneManagerDefault <>4__this; //Field offset: 0x20
		public SceneRef sceneRef; //Field offset: 0x28
		private LoadingScope <>7__wrap1; //Field offset: 0x30
		private MultiPeerSceneRoot <root>5__3; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <UnloadSceneCoroutine>d__41(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public enum PreferredRunners : int
	{
		Auto = null,
		Server = null,
		Client = null,
		InputAuthority = null,
	}

	public PreferredRunners PreferredRunner; //Field offset: 0x20
	public Component Component; //Field offset: 0x28
	private bool <IsOnSingleRunner>k__BackingField; //Field offset: 0x30
	internal string Guid; //Field offset: 0x38
	internal bool _showAtRuntime; //Field offset: 0x40
	internal NetworkRunner _runner; //Field offset: 0x48
	private ComponentType _componentType; //Field offset: 0x50
	private NetworkObject _networkObject; //Field offset: 0x58
	private bool _originalState; //Field offset: 0x60

	public bool DefaultState
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool Enabled
	{
		 get { } //Length: 220
		 set { } //Length: 320
	}

	public bool IsOnSingleRunner
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public RunnerVisibilityLink() { }

	private bool AssociateComponent(Component component) { }

	private void Awake() { }

	public bool get_DefaultState() { }

	internal bool get_Enabled() { }

	public bool get_IsOnSingleRunner() { }

	internal void Initialize(Component comp, NetworkRunner runner) { }

	internal void InvokeRefreshCommonObjectVisibilities(float time) { }

	internal bool IsInputAuth() { }

	private void OnDestroy() { }

	private void OnValidate() { }

	private void Reset() { }

	private void RetryRefreshCommonLinks() { }

	public void set_DefaultState(bool value) { }

	internal void set_Enabled(bool value) { }

	private void set_IsOnSingleRunner(bool value) { }

	public void SetEnabled(bool enabled) { }

	internal void SetupOnSingleRunnerLink(PreferredRunners preferredRunner) { }

}

