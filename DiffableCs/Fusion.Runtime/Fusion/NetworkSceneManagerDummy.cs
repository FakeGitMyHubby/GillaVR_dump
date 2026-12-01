namespace Fusion;

internal sealed class NetworkSceneManagerDummy : IndexedCollectionPropertyBagEnumerable<TContainer>
{

	public bool IsBusy
	{
		 get { } //Length: 8
	}

	public Scene MainRunnerScene
	{
		 get { } //Length: 80
	}

	public NetworkSceneManagerDummy() { }

	public bool get_IsBusy() { }

	public Scene get_MainRunnerScene() { }

	public SceneRef GetSceneRef(string sceneNameOrPath) { }

	public SceneRef GetSceneRef(GameObject gameObject) { }

	public void Initialize(NetworkRunner runner) { }

	public bool IsRunnerScene(Scene scene) { }

	public NetworkSceneAsyncOp LoadScene(SceneRef sceneRef, NetworkLoadSceneParameters parameters) { }

	public void MakeDontDestroyOnLoad(GameObject obj) { }

	public bool MoveGameObjectToScene(GameObject gameObject, SceneRef sceneRef) { }

	public void MoveToRunnerScene(GameObject obj) { }

	public bool OnSceneInfoChanged(NetworkSceneInfo sceneInfo, NetworkSceneInfoChangeSource changeSource) { }

	public void OnSceneInfoChanged() { }

	public void Shutdown() { }

	public bool TryGetPhysicsScene2D(out PhysicsScene2D scene2D) { }

	public bool TryGetPhysicsScene3D(out PhysicsScene scene3D) { }

	public NetworkSceneAsyncOp UnloadScene(SceneRef sceneRef) { }

}

