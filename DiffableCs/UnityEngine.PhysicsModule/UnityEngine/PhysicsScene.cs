namespace UnityEngine;

public struct PhysicsScene : PlayFabRequestEvent<JoinLobbyRequest>
{
	private int m_index; //Field offset: 0x0
	private int m_version; //Field offset: 0x4

	public int CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, RaycastHit[] results, float maxDistance = null, int layerMask = null, QueryTriggerInteraction queryTriggerInteraction = null) { }

	public bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance = null, int layerMask = null, QueryTriggerInteraction queryTriggerInteraction = null) { }

	public override bool Equals(object other) { }

	public bool Equals(PhysicsScene other) { }

	internal static PhysicsScene GetDefaultScene() { }

	public override int GetHashCode() { }

	private static bool Internal_CapsuleCast(PhysicsScene physicsScene, Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static int Internal_CapsuleCastNonAlloc(PhysicsScene physicsScene, Vector3 p0, Vector3 p1, float radius, Vector3 direction, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static int Internal_CapsuleCastNonAlloc_Injected(in PhysicsScene physicsScene, in Vector3 p0, in Vector3 p1, float radius, in Vector3 direction, ref ManagedSpanWrapper raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool Internal_Raycast(PhysicsScene physicsScene, Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool Internal_Raycast_Injected(in PhysicsScene physicsScene, in Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static int Internal_RaycastNonAlloc(PhysicsScene physicsScene, Ray ray, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static int Internal_RaycastNonAlloc_Injected(in PhysicsScene physicsScene, in Ray ray, ref ManagedSpanWrapper raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool Internal_RaycastTest(PhysicsScene physicsScene, Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool Internal_RaycastTest_Injected(in PhysicsScene physicsScene, in Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool Internal_SphereCast(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static int Internal_SphereCastNonAlloc(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static int Internal_SphereCastNonAlloc_Injected(in PhysicsScene physicsScene, in Vector3 origin, float radius, in Vector3 direction, ref ManagedSpanWrapper raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	public void InterpolateBodies() { }

	public bool IsValid() { }

	private static bool IsValid_Internal(PhysicsScene physicsScene) { }

	private static bool IsValid_Internal_Injected(in PhysicsScene physicsScene) { }

	public static bool op_Equality(PhysicsScene lhs, PhysicsScene rhs) { }

	public static bool op_Inequality(PhysicsScene lhs, PhysicsScene rhs) { }

	public int OverlapBox(Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation, int layerMask = null, QueryTriggerInteraction queryTriggerInteraction = null) { }

	private static int OverlapBoxNonAlloc_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static int OverlapBoxNonAlloc_Internal_Injected(in PhysicsScene physicsScene, in Vector3 center, in Vector3 halfExtents, Collider[] results, in Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	public int OverlapCapsule(Vector3 point0, Vector3 point1, float radius, Collider[] results, int layerMask = null, QueryTriggerInteraction queryTriggerInteraction = null) { }

	private static int OverlapCapsuleNonAlloc_Internal(PhysicsScene physicsScene, Vector3 point0, Vector3 point1, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static int OverlapCapsuleNonAlloc_Internal_Injected(in PhysicsScene physicsScene, in Vector3 point0, in Vector3 point1, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public int OverlapSphere(Vector3 position, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static int OverlapSphereNonAlloc_Internal(PhysicsScene physicsScene, Vector3 position, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static int OverlapSphereNonAlloc_Internal_Injected(in PhysicsScene physicsScene, in Vector3 position, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool Query_CapsuleCast(PhysicsScene physicsScene, Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool Query_CapsuleCast_Injected(in PhysicsScene physicsScene, in Vector3 point1, in Vector3 point2, float radius, in Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool Query_SphereCast(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool Query_SphereCast_Injected(in PhysicsScene physicsScene, in Vector3 origin, float radius, in Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public int Raycast(Vector3 origin, Vector3 direction, RaycastHit[] raycastHits, float maxDistance = null, int layerMask = null, QueryTriggerInteraction queryTriggerInteraction = null) { }

	public bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance = null, int layerMask = null, QueryTriggerInteraction queryTriggerInteraction = null) { }

	public bool Raycast(Vector3 origin, Vector3 direction, float maxDistance = null, int layerMask = null, QueryTriggerInteraction queryTriggerInteraction = null) { }

	public void ResetInterpolationPoses() { }

	public void Simulate(float step) { }

	public bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance = null, int layerMask = null, QueryTriggerInteraction queryTriggerInteraction = null) { }

	public int SphereCast(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance = null, int layerMask = null, QueryTriggerInteraction queryTriggerInteraction = null) { }

	public override string ToString() { }

}

