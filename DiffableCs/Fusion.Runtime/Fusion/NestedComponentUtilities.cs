namespace Fusion;

[Extension]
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

	[Extension]
	public static T EnsureRootComponentExists(Transform transform) { }

	[Extension]
	public static T[] FindObjectsOfTypeInOrder(Scene scene, bool includeInactive = null) { }

	[Extension]
	public static void FindObjectsOfTypeInOrder(Scene scene, List<T> list, bool includeInactive = null) { }

	[Extension]
	public static TCast[] FindObjectsOfTypeInOrder(Scene scene, bool includeInactive = null) { }

	[Extension]
	public static void FindObjectsOfTypeInOrder(Scene scene, List<TCast> list, bool includeInactive = null) { }

	[Extension]
	public static T GetNestedComponentInChildren(Transform t, bool includeInactive) { }

	[Extension]
	public static T GetNestedComponentInParent(Transform t) { }

	[Extension]
	public static T GetNestedComponentInParents(Transform t) { }

	[Extension]
	public static List<T> GetNestedComponentsInChildren(Transform t, List<T> list, bool includeInactive = null) { }

	[Extension]
	public static List<T> GetNestedComponentsInChildren(Transform t, List<T> list, bool includeInactive = null, Type[] stopOn) { }

	[Extension]
	public static void GetNestedComponentsInChildren(Transform t, bool includeInactive, List<T> list) { }

	[Extension]
	public static void GetNestedComponentsInParents(Transform t, List<T> list) { }

	[Extension]
	public static void GetNestedComponentsInParents(Transform t, List<T> list) { }

	[Extension]
	public static T GetParentComponent(Transform t) { }

}

