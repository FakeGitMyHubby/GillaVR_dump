namespace UnityEngine.SceneManagement;

public struct Scene
{
	private SceneHandle m_Handle; //Field offset: 0x0

	public int buildIndex
	{
		 get { } //Length: 68
	}

	internal string guid
	{
		 get { } //Length: 8
	}

	public SceneHandle handle
	{
		 get { } //Length: 8
	}

	public bool isDirty
	{
		 get { } //Length: 72
	}

	public bool isLoaded
	{
		 get { } //Length: 72
	}

	public bool isSubScene
	{
		 get { } //Length: 72
	}

	public string name
	{
		 get { } //Length: 8
	}

	public string path
	{
		 get { } //Length: 8
	}

	public int rootCount
	{
		 get { } //Length: 68
	}

	public override bool Equals(object other) { }

	public int get_buildIndex() { }

	internal string get_guid() { }

	public SceneHandle get_handle() { }

	public bool get_isDirty() { }

	public bool get_isLoaded() { }

	public bool get_isSubScene() { }

	public string get_name() { }

	public string get_path() { }

	public int get_rootCount() { }

	private static int GetBuildIndexInternal(SceneHandle sceneHandle) { }

	private static int GetBuildIndexInternal_Injected(in SceneHandle sceneHandle) { }

	private static string GetGUIDInternal(SceneHandle sceneHandle) { }

	private static void GetGUIDInternal_Injected(in SceneHandle sceneHandle, out ManagedSpanWrapper ret) { }

	public override int GetHashCode() { }

	private static bool GetIsDirtyInternal(SceneHandle sceneHandle) { }

	private static bool GetIsDirtyInternal_Injected(in SceneHandle sceneHandle) { }

	private static bool GetIsLoadedInternal(SceneHandle sceneHandle) { }

	private static bool GetIsLoadedInternal_Injected(in SceneHandle sceneHandle) { }

	private static string GetNameInternal(SceneHandle sceneHandle) { }

	private static void GetNameInternal_Injected(in SceneHandle sceneHandle, out ManagedSpanWrapper ret) { }

	private static string GetPathInternal(SceneHandle sceneHandle) { }

	private static void GetPathInternal_Injected(in SceneHandle sceneHandle, out ManagedSpanWrapper ret) { }

	private static int GetRootCountInternal(SceneHandle sceneHandle) { }

	private static int GetRootCountInternal_Injected(in SceneHandle sceneHandle) { }

	public GameObject[] GetRootGameObjects() { }

	public void GetRootGameObjects(List<GameObject> rootGameObjects) { }

	private static void GetRootGameObjectsInternalArray(SceneHandle sceneHandle, out GameObject[] resultRootArray) { }

	private static void GetRootGameObjectsInternalArray_Injected(in SceneHandle sceneHandle, out GameObject[] resultRootArray) { }

	private static void GetRootGameObjectsInternalList(SceneHandle sceneHandle, out List<GameObject> resultRootList) { }

	private static void GetRootGameObjectsInternalList_Injected(in SceneHandle sceneHandle, out List<GameObject> resultRootList) { }

	private static bool IsSubScene(SceneHandle sceneHandle) { }

	private static bool IsSubScene_Injected(in SceneHandle sceneHandle) { }

	public bool IsValid() { }

	private static bool IsValidInternal(SceneHandle sceneHandle) { }

	private static bool IsValidInternal_Injected(in SceneHandle sceneHandle) { }

	public static bool op_Equality(Scene lhs, Scene rhs) { }

	public static bool op_Inequality(Scene lhs, Scene rhs) { }

	private bool ValidateGetRootGameObjects() { }

}

