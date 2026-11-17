namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/PhysicsSceneHandle2D.h")]
public struct PhysicsScene2D : IEquatable<Angle>
{
	private int m_Handle; //Field offset: 0x0

	public override bool Equals(object other) { }

	public bool Equals(PhysicsScene2D other) { }

	public override int GetHashCode() { }

	public RaycastHit2D GetRayIntersection(Ray ray, float distance, int layerMask = null) { }

	public int GetRayIntersection(Ray ray, float distance, RaycastHit2D[] results, int layerMask = null) { }

	[NativeMethod("GetRayIntersection_Binding")]
	[StaticAccessor("PhysicsQuery2D", 2)]
	private static RaycastHit2D GetRayIntersection_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask) { }

	private static void GetRayIntersection_Internal_Injected(in PhysicsScene2D physicsScene, in Vector3 origin, in Vector3 direction, float distance, int layerMask, out RaycastHit2D ret) { }

	[NativeMethod("GetRayIntersectionArray_Binding")]
	[StaticAccessor("PhysicsQuery2D", 2)]
	private static int GetRayIntersectionArray_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask, RaycastHit2D[] results) { }

	private static int GetRayIntersectionArray_Internal_Injected(in PhysicsScene2D physicsScene, in Vector3 origin, in Vector3 direction, float distance, int layerMask, ref ManagedSpanWrapper results) { }

	public bool IsValid() { }

	[NativeMethod("IsPhysicsSceneValid")]
	[StaticAccessor("GetPhysicsManager2D()", 1)]
	private static bool IsValid_Internal(PhysicsScene2D physicsScene) { }

	private static bool IsValid_Internal_Injected(in PhysicsScene2D physicsScene) { }

	public static bool op_Inequality(PhysicsScene2D lhs, PhysicsScene2D rhs) { }

	public int OverlapBox(Vector2 point, Vector2 size, float angle, Collider2D[] results, int layerMask = null) { }

	[NativeMethod("OverlapBoxArray_Binding")]
	[StaticAccessor("PhysicsQuery2D", 2)]
	private static int OverlapBoxArray_Internal(PhysicsScene2D physicsScene, Vector2 point, Vector2 size, float angle, ContactFilter2D contactFilter, Collider2D[] results) { }

	private static int OverlapBoxArray_Internal_Injected(in PhysicsScene2D physicsScene, in Vector2 point, in Vector2 size, float angle, in ContactFilter2D contactFilter, Collider2D[] results) { }

	public int OverlapCircle(Vector2 point, float radius, Collider2D[] results, int layerMask = null) { }

	[NativeMethod("OverlapCircleArray_Binding")]
	[StaticAccessor("PhysicsQuery2D", 2)]
	private static int OverlapCircleArray_Internal(PhysicsScene2D physicsScene, Vector2 point, float radius, ContactFilter2D contactFilter, Collider2D[] results) { }

	private static int OverlapCircleArray_Internal_Injected(in PhysicsScene2D physicsScene, in Vector2 point, float radius, in ContactFilter2D contactFilter, Collider2D[] results) { }

	[IsReadOnly]
	public NativeArray<RaycastHit2D> Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, Allocator allocator = null) { }

	public int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results) { }

	public int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	public int Raycast(Vector2 origin, Vector2 direction, float distance, RaycastHit2D[] results, int layerMask = null) { }

	public RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter) { }

	public RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask = null) { }

	[NativeMethod("Raycast_Binding")]
	[StaticAccessor("PhysicsQuery2D", 2)]
	private static RaycastHit2D Raycast_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter) { }

	private static void Raycast_Internal_Injected(in PhysicsScene2D physicsScene, in Vector2 origin, in Vector2 direction, float distance, in ContactFilter2D contactFilter, out RaycastHit2D ret) { }

	[NativeMethod("RaycastArray_Binding")]
	[StaticAccessor("PhysicsQuery2D", 2)]
	private static int RaycastArray_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	private static int RaycastArray_Internal_Injected(in PhysicsScene2D physicsScene, in Vector2 origin, in Vector2 direction, float distance, in ContactFilter2D contactFilter, ref ManagedSpanWrapper results) { }

	[NativeMethod("RaycastList_Binding")]
	[StaticAccessor("PhysicsQuery2D", 2)]
	private static int RaycastList_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results) { }

	private static int RaycastList_Internal_Injected(in PhysicsScene2D physicsScene, in Vector2 origin, in Vector2 direction, float distance, in ContactFilter2D contactFilter, ref BlittableListWrapper results) { }

	[NativeMethod("RaycastNativeArray_Binding")]
	[StaticAccessor("PhysicsQuery2D", 2)]
	private static PhysicsBuffer2D RaycastNativeArray_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, Allocator allocator) { }

	private static void RaycastNativeArray_Internal_Injected(in PhysicsScene2D physicsScene, in Vector2 origin, in Vector2 direction, float distance, in ContactFilter2D contactFilter, Allocator allocator, out PhysicsBuffer2D ret) { }

	public bool Simulate(float deltaTime, int simulationLayers = null) { }

	[ExcludeFromDocs]
	public bool Simulate(float deltaTime) { }

	public override string ToString() { }

}

