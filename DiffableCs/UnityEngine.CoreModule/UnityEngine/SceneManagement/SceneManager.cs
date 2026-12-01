namespace UnityEngine.SceneManagement;

public class SceneManager
{
	internal static bool s_AllowLoadScene; //Field offset: 0x0
	private static UnityAction<Scene, LoadSceneMode> sceneLoaded; //Field offset: 0x8
	private static UnityAction<Scene> sceneUnloaded; //Field offset: 0x10
	private static UnityAction<Scene, Scene> activeSceneChanged; //Field offset: 0x18

	public static event UnityAction<Scene, LoadSceneMode> sceneLoaded
	{
		 add { } //Length: 244
		 remove { } //Length: 244
	}

	public static event UnityAction<Scene> sceneUnloaded
	{
		 add { } //Length: 244
		 remove { } //Length: 244
	}

	public static int sceneCount
	{
		 get { } //Length: 40
	}

	public static int sceneCountInBuildSettings
	{
		 get { } //Length: 96
	}

	private static SceneManager() { }

	public static void add_sceneLoaded(UnityAction<Scene, LoadSceneMode> value) { }

	public static void add_sceneUnloaded(UnityAction<Scene> value) { }

	public static Scene CreateScene(string sceneName, CreateSceneParameters parameters) { }

	public static Scene CreateScene(string sceneName) { }

	private static void CreateScene_Injected(ref ManagedSpanWrapper sceneName, in CreateSceneParameters parameters, out Scene ret) { }

	public static int get_sceneCount() { }

	public static int get_sceneCountInBuildSettings() { }

	public static Scene GetActiveScene() { }

	private static void GetActiveScene_Injected(out Scene ret) { }

	public static Scene GetSceneAt(int index) { }

	private static void GetSceneAt_Injected(int index, out Scene ret) { }

	public static Scene GetSceneByBuildIndex(int buildIndex) { }

	private static void Internal_ActiveSceneChanged(Scene previousActiveScene, Scene newActiveScene) { }

	private static void Internal_SceneLoaded(Scene scene, LoadSceneMode mode) { }

	private static void Internal_SceneUnloaded(Scene scene) { }

	internal static AsyncOperation LoadFirstScene_Internal(bool async) { }

	public static AsyncOperation LoadSceneAsync(int sceneBuildIndex, LoadSceneParameters parameters) { }

	public static AsyncOperation LoadSceneAsync(string sceneName) { }

	public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneParameters parameters) { }

	private static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	public static void MergeScenes(Scene sourceScene, Scene destinationScene) { }

	private static void MergeScenes_Injected(in Scene sourceScene, in Scene destinationScene) { }

	public static void MoveGameObjectToScene(GameObject go, Scene scene) { }

	private static void MoveGameObjectToScene_Injected(nint go, in Scene scene) { }

	public static void remove_sceneLoaded(UnityAction<Scene, LoadSceneMode> value) { }

	public static void remove_sceneUnloaded(UnityAction<Scene> value) { }

	public static bool SetActiveScene(Scene scene) { }

	private static bool SetActiveScene_Injected(in Scene scene) { }

	public static AsyncOperation UnloadSceneAsync(Scene scene) { }

	private static AsyncOperation UnloadSceneAsyncInternal(Scene scene, UnloadSceneOptions options) { }

	private static nint UnloadSceneAsyncInternal_Injected(in Scene scene, UnloadSceneOptions options) { }

}

