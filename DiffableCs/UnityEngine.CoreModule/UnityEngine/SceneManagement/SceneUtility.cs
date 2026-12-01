namespace UnityEngine.SceneManagement;

public static class SceneUtility
{

	public static int GetBuildIndexByScenePath(string scenePath) { }

	private static int GetBuildIndexByScenePath_Injected(ref ManagedSpanWrapper scenePath) { }

	public static string GetScenePathByBuildIndex(int buildIndex) { }

	private static void GetScenePathByBuildIndex_Injected(int buildIndex, out ManagedSpanWrapper ret) { }

}

