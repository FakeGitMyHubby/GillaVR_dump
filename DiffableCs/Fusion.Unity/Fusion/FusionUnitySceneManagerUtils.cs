namespace Fusion;

[Extension]
public static class FusionUnitySceneManagerUtils
{
	[CompilerGenerated]
	private struct <>c__DisplayClass9_0
	{
		public string json; //Field offset: 0x0

	}

	public class SceneEqualityComparer : Func<GillaDynamite, bool>
	{

		public SceneEqualityComparer() { }

		public bool Equals(Scene x, Scene y) { }

		public int GetHashCode(Scene obj) { }

	}

	private static readonly List<GameObject> _reusableGameObjectList; //Field offset: 0x0

	private static FusionUnitySceneManagerUtils() { }

	[Extension]
	public static bool CanBeUnloaded(Scene scene) { }

	[Extension]
	public static int CompareRawHandle(Scene scene, EntityId id) { }

	[Extension]
	public static string Dump(Scene scene) { }

	[Extension]
	public static string Dump(LoadSceneParameters loadSceneParameters) { }

	[Extension]
	public static T FindComponent(Scene scene, bool includeInactive = null) { }

	private static T GetComponentInChildrenFiltered(GameObject root, bool includeInactive, Predicate<T> exclude) { }

	[Extension]
	public static T GetComponentInHierarchyOrder(Scene scene, bool includeInactive = null, Predicate<T> exclude = null) { }

	[Extension]
	public static void GetComponents(Scene scene, List<T> results, bool includeInactive) { }

	[Extension]
	public static T[] GetComponents(Scene scene, bool includeInactive, out GameObject[] rootObjects) { }

	[Extension]
	public static T[] GetComponents(Scene scene, bool includeInactive) { }

	[Extension]
	public static T[] GetComponentsInHierarchyOrder(Scene scene, bool includeInactive = null, Predicate<T> exclude = null) { }

	public static T[] GetComponentsInHierarchyOrder(IList<GameObject> roots, bool includeInactive = null, Predicate<T> exclude = null) { }

	internal static ReadOnlySpan<char> GetFileNameWithoutExtension(ReadOnlySpan<char> nameOrPath) { }

	public static void GetFileNameWithoutExtensionPosition(string nameOrPath, out int index, out int length) { }

	[Extension]
	public static LocalPhysicsMode GetLocalPhysicsMode(Scene scene) { }

	[Extension]
	public static ulong GetRawHandle(Scene scene) { }

	[Extension]
	public static void GetRootGameObjectsInHierarchyOrder(Scene scene, List<GameObject> rootGameObjects) { }

	public static int GetSceneBuildIndex(string nameOrPath) { }

	public static int GetSceneIndex(IList<string> scenePathsOrNames, string nameOrPath) { }

	[Extension]
	public static T GetSingleComponentOrThrow(Scene scene, bool includeInactive = null, Predicate<T> exclude = null) { }

	[Extension]
	public static bool IsAddedToBuildSettings(Scene scene) { }

}

