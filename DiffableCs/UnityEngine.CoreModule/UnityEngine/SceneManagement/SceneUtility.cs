namespace UnityEngine.SceneManagement;

[NativeHeader("Runtime/Export/SceneManager/SceneUtility.bindings.h")]
public static class SceneUtility
{

	[StaticAccessor("SceneUtilityBindings", 2)]
	public static int GetBuildIndexByScenePath(string scenePath) { }

	private static int GetBuildIndexByScenePath_Injected(ref ManagedSpanWrapper scenePath) { }

	[StaticAccessor("SceneUtilityBindings", 2)]
	public static string GetScenePathByBuildIndex(int buildIndex) { }

	private static void GetScenePathByBuildIndex_Injected(int buildIndex, out ManagedSpanWrapper ret) { }

}

