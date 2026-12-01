namespace UnityEngine;

public class Physics2D
{
	private static List<Rigidbody2D> m_LastDisabledRigidbody2D; //Field offset: 0x0

	public static PhysicsScene2D defaultPhysicsScene
	{
		 get { } //Length: 8
	}

	public static Vector2 gravity
	{
		 get { } //Length: 124
	}

	public static bool queriesHitTriggers
	{
		 get { } //Length: 40
	}

	public static SimulationMode2D simulationMode
	{
		 get { } //Length: 40
	}

	private static Physics2D() { }

	public static PhysicsScene2D get_defaultPhysicsScene() { }

	public static Vector2 get_gravity() { }

	private static void get_gravity_Injected(out Vector2 ret) { }

	public static bool get_queriesHitTriggers() { }

	public static SimulationMode2D get_simulationMode() { }

	public static RaycastHit2D GetRayIntersection(Ray ray, float distance, int layerMask = null) { }

	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance, int layerMask = null) { }

	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance) { }

	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray) { }

	private static RaycastHit2D[] GetRayIntersectionAll_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask) { }

	private static void GetRayIntersectionAll_Internal_Injected(in PhysicsScene2D physicsScene, in Vector3 origin, in Vector3 direction, float distance, int layerMask, out BlittableArrayWrapper ret) { }

	public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results, float distance, int layerMask = null) { }

	public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results) { }

	public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results, float distance) { }

	public static NativeArray<RaycastHit2D> Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, float distance = null, Allocator allocator = null) { }

	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth) { }

	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth) { }

	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask) { }

	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance) { }

	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction) { }

	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results, float distance) { }

	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, List<RaycastHit2D> results, float distance = null) { }

	internal static bool Simulate_Internal(PhysicsScene2D physicsScene, float deltaTime, int simulationLayers) { }

	private static bool Simulate_Internal_Injected(in PhysicsScene2D physicsScene, float deltaTime, int simulationLayers) { }

}

