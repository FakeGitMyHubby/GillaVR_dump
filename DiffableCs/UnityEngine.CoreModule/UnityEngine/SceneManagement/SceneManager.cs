namespace UnityEngine.SceneManagement;

[NativeHeader("Runtime/Export/SceneManager/SceneManager.bindings.h")]
[RequiredByNativeCode]
public class SceneManager
{
	internal static bool s_AllowLoadScene; //Field offset: 0x0
	[CompilerGenerated]
	private static UnityAction<Scene, LoadSceneMode> sceneLoaded; //Field offset: 0x8
	[CompilerGenerated]
	private static UnityAction<Scene> sceneUnloaded; //Field offset: 0x10
	[CompilerGenerated]
	private static UnityAction<Scene, Scene> activeSceneChanged; //Field offset: 0x18

	public static event UnityAction<Scene, LoadSceneMode> sceneLoaded
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static event UnityAction<Scene> sceneUnloaded
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static int sceneCount
	{
		[NativeHeader("Runtime/SceneManager/SceneManager.h")]
		[NativeMethod("GetSceneCount")]
		[StaticAccessor("GetSceneManager()", 0)]
		 get { } //Length: 40
	}

	public static int sceneCountInBuildSettings
	{
		 get { } //Length: 96
	}

	private static SceneManager() { }

	[CompilerGenerated]
	public static void add_sceneLoaded(UnityAction<Scene, LoadSceneMode> value) { }

	[CompilerGenerated]
	public static void add_sceneUnloaded(UnityAction<Scene> value) { }

	[NativeMethod(ThrowsException = True)]
	[StaticAccessor("SceneManagerBindings", 2)]
	public static Scene CreateScene(string sceneName, CreateSceneParameters parameters) { }

	public static Scene CreateScene(string sceneName) { }

	private static void CreateScene_Injected(ref ManagedSpanWrapper sceneName, in CreateSceneParameters parameters, out Scene ret) { }

	[NativeHeader("Runtime/SceneManager/SceneManager.h")]
	[NativeMethod("GetSceneCount")]
	[StaticAccessor("GetSceneManager()", 0)]
	public static int get_sceneCount() { }

	public static int get_sceneCountInBuildSettings() { }

	[StaticAccessor("SceneManagerBindings", 2)]
	public static Scene GetActiveScene() { }

	private static void GetActiveScene_Injected(out Scene ret) { }

	[NativeMethod(ThrowsException = True)]
	[StaticAccessor("SceneManagerBindings", 2)]
	public static Scene GetSceneAt(int index) { }

	private static void GetSceneAt_Injected(int index, out Scene ret) { }

	public static Scene GetSceneByBuildIndex(int buildIndex) { }

	[RequiredByNativeCode]
	private static void Internal_ActiveSceneChanged(Scene previousActiveScene, Scene newActiveScene) { }

	[RequiredByNativeCode]
	private static void Internal_SceneLoaded(Scene scene, LoadSceneMode mode) { }

	[RequiredByNativeCode]
	private static void Internal_SceneUnloaded(Scene scene) { }

	[RequiredByNativeCode]
	internal static AsyncOperation LoadFirstScene_Internal(bool async) { }

	public static AsyncOperation LoadSceneAsync(int sceneBuildIndex, LoadSceneParameters parameters) { }

	[ExcludeFromDocs]
	public static AsyncOperation LoadSceneAsync(string sceneName) { }

	public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneParameters parameters) { }

	private static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	[NativeMethod(ThrowsException = True)]
	[StaticAccessor("SceneManagerBindings", 2)]
	public static void MergeScenes(Scene sourceScene, Scene destinationScene) { }

	private static void MergeScenes_Injected(in Scene sourceScene, in Scene destinationScene) { }

	[NativeMethod(ThrowsException = True)]
	[StaticAccessor("SceneManagerBindings", 2)]
	public static void MoveGameObjectToScene(GameObject go, Scene scene) { }

	private static void MoveGameObjectToScene_Injected(nint go, in Scene scene) { }

	[CompilerGenerated]
	public static void remove_sceneLoaded(UnityAction<Scene, LoadSceneMode> value) { }

	[CompilerGenerated]
	public static void remove_sceneUnloaded(UnityAction<Scene> value) { }

	[NativeMethod(ThrowsException = True)]
	[StaticAccessor("SceneManagerBindings", 2)]
	public static bool SetActiveScene(Scene scene) { }

	private static bool SetActiveScene_Injected(in Scene scene) { }

	public static AsyncOperation UnloadSceneAsync(Scene scene) { }

	[NativeMethod(ThrowsException = True)]
	[StaticAccessor("SceneManagerBindings", 2)]
	private static AsyncOperation UnloadSceneAsyncInternal(Scene scene, UnloadSceneOptions options) { }

	private static nint UnloadSceneAsyncInternal_Injected(in Scene scene, UnloadSceneOptions options) { }

}

