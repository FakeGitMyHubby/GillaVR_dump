namespace Fusion;

public static class NestedComponentUtilities
{
	public struct CollisionEnterData
	{
		public float ImpactAlignment; //Field offset: 0x0
		public float RelativeVelocity; //Field offset: 0x4

	}

	private static Queue<Transform> nodesQueue; //Field offset: 0x0
	private static Stack<Transform> nodeStack; //Field offset: 0x8

	private static NestedComponentUtilities() { }

	public static T EnsureRootComponentExists(Transform transform) { }

	public static TSearch[] FindObjectsOfTypeInOrder(Scene scene, bool includeInactive = null) { }

	public static void FindObjectsOfTypeInOrder(Scene scene, List<TStop> list, bool includeInactive = null) { }

	public static T[] FindObjectsOfTypeInOrder(Scene scene, bool includeInactive = null) { }

	public static void FindObjectsOfTypeInOrder(Scene scene, List<TCast> list, bool includeInactive = null) { }

	public static T GetNestedComponentInChildren(Transform t, bool includeInactive) { }

	public static T GetNestedComponentInParent(Transform t) { }

	public static T GetNestedComponentInParents(Transform t) { }

	public static List<T> GetNestedComponentsInChildren(Transform t, List<T> list, bool includeInactive = null) { }

	public static List<T> GetNestedComponentsInChildren(Transform t, List<T> list, bool includeInactive = null, Type[] stopOn) { }

	public static void GetNestedComponentsInChildren(Transform t, bool includeInactive, List<TStopOn> list) { }

	public static void GetNestedComponentsInParents(Transform t, List<TStopOn> list) { }

	public static void GetNestedComponentsInParents(Transform t, List<T> list) { }

	public static T GetParentComponent(Transform t) { }

}

