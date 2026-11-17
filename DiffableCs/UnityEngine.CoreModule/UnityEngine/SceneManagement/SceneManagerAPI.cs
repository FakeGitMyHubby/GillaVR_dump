namespace UnityEngine.SceneManagement;

public class SceneManagerAPI
{
	private static SceneManagerAPI s_DefaultAPI; //Field offset: 0x0
	[CompilerGenerated]
	private static SceneManagerAPI <overrideAPI>k__BackingField; //Field offset: 0x8

	internal static SceneManagerAPI ActiveAPI
	{
		 get { } //Length: 168
	}

	public static SceneManagerAPI overrideAPI
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 96
	}

	private static SceneManagerAPI() { }

	protected internal SceneManagerAPI() { }

	internal static SceneManagerAPI get_ActiveAPI() { }

	[CompilerGenerated]
	public static SceneManagerAPI get_overrideAPI() { }

	protected internal virtual int GetNumScenesInBuildSettings() { }

	protected internal virtual Scene GetSceneByBuildIndex(int buildIndex) { }

	protected internal virtual AsyncOperation LoadFirstScene(bool mustLoadAsync) { }

	protected internal virtual AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	[CompilerGenerated]
	public static void set_overrideAPI(SceneManagerAPI value) { }

	protected internal virtual AsyncOperation UnloadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess) { }

}

