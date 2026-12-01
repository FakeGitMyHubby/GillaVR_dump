namespace UnityEngine;

public class Physics
{
	private static Action<PhysicsScene, NativeArray<ModifiableContactPair>> ContactModifyEvent; //Field offset: 0x0
	private static Action<PhysicsScene, NativeArray<ModifiableContactPair>> ContactModifyEventCCD; //Field offset: 0x8
	private static Action<PhysicsScene, nint, int, bool> GenericContactModifyEvent; //Field offset: 0x10
	private static ContactEventDelegate ContactEvent; //Field offset: 0x18
	private static readonly Collision s_ReusableCollision; //Field offset: 0x20

	public static bool autoSimulation
	{
		 get { } //Length: 116
	}

	public static PhysicsScene defaultPhysicsScene
	{
		 get { } //Length: 8
	}

	public static Vector3 gravity
	{
		 get { } //Length: 140
		 set { } //Length: 132
	}

	public static bool invokeCollisionCallbacks
	{
		 get { } //Length: 40
	}

	public static bool queriesHitBackfaces
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	public static bool reuseCollisionCallbacks
	{
		 get { } //Length: 40
	}

	public static SimulationMode simulationMode
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	private static Physics() { }

	public static bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static int CapsuleCastNonAlloc(Vector3 point1, Vector3 point2, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool CheckBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layermask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool CheckBox_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Quaternion orientation, int layermask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool CheckBox_Internal_Injected(in PhysicsScene physicsScene, in Vector3 center, in Vector3 halfExtents, in Quaternion orientation, int layermask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool CheckCapsule_Internal(PhysicsScene physicsScene, Vector3 start, Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool CheckCapsule_Internal_Injected(in PhysicsScene physicsScene, in Vector3 start, in Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool CheckSphere(Vector3 position, float radius, int layerMask) { }

	public static bool CheckSphere(Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool CheckSphere_Internal(PhysicsScene physicsScene, Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool CheckSphere_Internal_Injected(in PhysicsScene physicsScene, in Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool get_autoSimulation() { }

	public static PhysicsScene get_defaultPhysicsScene() { }

	public static Vector3 get_gravity() { }

	private static void get_gravity_Injected(out Vector3 ret) { }

	public static bool get_invokeCollisionCallbacks() { }

	public static bool get_queriesHitBackfaces() { }

	public static bool get_reuseCollisionCallbacks() { }

	public static SimulationMode get_simulationMode() { }

	internal static Component GetBodyByInstanceID(EntityId entityId) { }

	private static nint GetBodyByInstanceID_Injected(in EntityId entityId) { }

	internal static Collider GetColliderByInstanceID(EntityId entityId) { }

	private static nint GetColliderByInstanceID_Injected(in EntityId entityId) { }

	private static Collision GetCollisionToReport(in ContactPairHeader header, in ContactPair pair, bool flipped) { }

	private static void GetCurrentIntegrationInfo(out nint integration) { }

	public static IntegrationInfo GetCurrentIntegrationInfo() { }

	public static void IgnoreCollision(Collider collider1, Collider collider2, bool ignore) { }

	public static void IgnoreCollision(Collider collider1, Collider collider2) { }

	private static void IgnoreCollision_Injected(nint collider1, nint collider2, bool ignore) { }

	private static RaycastHit[] Internal_RaycastAll(PhysicsScene physicsScene, Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static void Internal_RaycastAll_Injected(in PhysicsScene physicsScene, in Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction, out BlittableArrayWrapper ret) { }

	internal static void InterpolateBodies_Internal(PhysicsScene physicsScene) { }

	private static void InterpolateBodies_Internal_Injected(in PhysicsScene physicsScene) { }

	public static bool Linecast(Vector3 start, Vector3 end, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool Linecast(Vector3 start, Vector3 end, out RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static void OnSceneContact(PhysicsScene scene, nint buffer, int count) { }

	private static void OnSceneContactModify(PhysicsScene scene, nint buffer, int count, bool isCCD) { }

	public static Collider[] OverlapBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static Collider[] OverlapBox_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static Collider[] OverlapBox_Internal_Injected(in PhysicsScene physicsScene, in Vector3 center, in Vector3 halfExtents, in Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static int OverlapCapsuleNonAlloc(Vector3 point0, Vector3 point1, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static Collider[] OverlapSphere(Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static Collider[] OverlapSphere_Internal(PhysicsScene physicsScene, Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static Collider[] OverlapSphere_Internal_Injected(in PhysicsScene physicsScene, in Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static int OverlapSphereNonAlloc(Vector3 position, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static void PhysXOnSceneContactModify(PhysicsScene scene, nint buffer, int count, bool isCCD) { }

	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask) { }

	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance) { }

	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo) { }

	public static bool Raycast(Vector3 origin, Vector3 direction) { }

	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance) { }

	public static bool Raycast(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool Raycast(Ray ray, float maxDistance) { }

	public static bool Raycast(Ray ray) { }

	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance) { }

	public static bool Raycast(Ray ray, out RaycastHit hitInfo) { }

	public static bool Raycast(Ray ray, float maxDistance, int layerMask) { }

	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance) { }

	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask) { }

	public static RaycastHit[] RaycastAll(Ray ray) { }

	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance) { }

	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask) { }

	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction) { }

	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask) { }

	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results) { }

	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results) { }

	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance) { }

	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask) { }

	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance) { }

	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static void ReportContacts(ReadOnly<ContactPairHeader> array) { }

	internal static void ResetInterpolationPoses_Internal(PhysicsScene physicsScene) { }

	private static void ResetInterpolationPoses_Internal_Injected(in PhysicsScene physicsScene) { }

	private static void SendOnCollisionEnter(Component component, Collision collision) { }

	private static void SendOnCollisionEnter_Injected(nint component, Collision collision) { }

	private static void SendOnCollisionExit(Component component, Collision collision) { }

	private static void SendOnCollisionExit_Injected(nint component, Collision collision) { }

	private static void SendOnCollisionStay(Component component, Collision collision) { }

	private static void SendOnCollisionStay_Injected(nint component, Collision collision) { }

	public static void set_gravity(Vector3 value) { }

	private static void set_gravity_Injected(in Vector3 value) { }

	public static void set_queriesHitBackfaces(bool value) { }

	public static void set_simulationMode(SimulationMode value) { }

	internal static void Simulate_Internal(PhysicsScene physicsScene, float step, SimulationStage stages, SimulationOption options) { }

	private static void Simulate_Internal_Injected(in PhysicsScene physicsScene, float step, SimulationStage stages, SimulationOption options) { }

	public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask) { }

	public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static void SyncTransforms() { }

}

