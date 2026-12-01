namespace Fusion;

public static class FusionUnitySceneManagerUtils
{
	private struct <>c__DisplayClass9_0
	{
		public string json; //Field offset: 0x0

	}

	public class SceneEqualityComparer : T
	{

		public SceneEqualityComparer() { }

		public bool Equals(Scene x, Scene y) { }

		public int GetHashCode(Scene obj) { }

	}

	private static readonly List<GameObject> _reusableGameObjectList; //Field offset: 0x0

	private static FusionUnitySceneManagerUtils() { }

	public static bool CanBeUnloaded(Scene scene) { }

	public static int CompareRawHandle(Scene scene, EntityId id) { }

	public static string Dump(Scene scene) { }

	public static string Dump(LoadSceneParameters loadSceneParameters) { }

	public static T FindComponent(Scene scene, bool includeInactive = null) { }

	private static T GetComponentInChildrenFiltered(GameObject root, bool includeInactive, Predicate<T> exclude) { }

	public static T GetComponentInHierarchyOrder(Scene scene, bool includeInactive = null, Predicate<T> exclude = null) { }

	public static void GetComponents(Scene scene, List<T> results, bool includeInactive) { }

	public static T[] GetComponents(Scene scene, bool includeInactive, out GameObject[] rootObjects) { }

	public static T[] GetComponents(Scene scene, bool includeInactive) { }

	public static T[] GetComponentsInHierarchyOrder(Scene scene, bool includeInactive = null, Predicate<T> exclude = null) { }

	public static T[] GetComponentsInHierarchyOrder(IList<GameObject> roots, bool includeInactive = null, Predicate<T> exclude = null) { }

	internal static ReadOnlySpan<char> GetFileNameWithoutExtension(ReadOnlySpan<char> nameOrPath) { }

	public static void GetFileNameWithoutExtensionPosition(string nameOrPath, out int index, out int length) { }

	public static LocalPhysicsMode GetLocalPhysicsMode(Scene scene) { }

	public static ulong GetRawHandle(Scene scene) { }

	public static void GetRootGameObjectsInHierarchyOrder(Scene scene, List<GameObject> rootGameObjects) { }

	public static int GetSceneBuildIndex(string nameOrPath) { }

	public static int GetSceneIndex(IList<string> scenePathsOrNames, string nameOrPath) { }

	public static T GetSingleComponentOrThrow(Scene scene, bool includeInactive = null, Predicate<T> exclude = null) { }

	public static bool IsAddedToBuildSettings(Scene scene) { }

}

