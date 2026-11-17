namespace UnityEngine;

[NativeHeader("Modules/Physics/PhysicsQuery.h")]
[NativeHeader("Modules/Physics/PhysicsManager.h")]
[StaticAccessor("GetPhysicsManager()", 0)]
public class Physics
{
	[CompilerGenerated]
	private static Action<PhysicsScene, NativeArray<ModifiableContactPair>> ContactModifyEvent; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<PhysicsScene, NativeArray<ModifiableContactPair>> ContactModifyEventCCD; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<PhysicsScene, nint, int, bool> GenericContactModifyEvent; //Field offset: 0x10
	[CompilerGenerated]
	private static ContactEventDelegate ContactEvent; //Field offset: 0x18
	private static readonly Collision s_ReusableCollision; //Field offset: 0x20

	[EditorBrowsable(1)]
	[ExcludeFromDocs]
	[Obsolete("Physics.autoSimulation has been replaced by Physics.simulationMode", False)]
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
		[NativeMethod(IsThreadSafe = True)]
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

	public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[FreeFunction("Physics::CapsuleTest")]
	private static bool CheckCapsule_Internal(PhysicsScene physicsScene, Vector3 start, Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool CheckCapsule_Internal_Injected(in PhysicsScene physicsScene, in Vector3 start, in Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool CheckSphere(Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	public static bool CheckSphere(Vector3 position, float radius, int layerMask) { }

	[FreeFunction("Physics::SphereTest")]
	private static bool CheckSphere_Internal(PhysicsScene physicsScene, Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static bool CheckSphere_Internal_Injected(in PhysicsScene physicsScene, in Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool get_autoSimulation() { }

	public static PhysicsScene get_defaultPhysicsScene() { }

	[NativeMethod(IsThreadSafe = True)]
	public static Vector3 get_gravity() { }

	private static void get_gravity_Injected(out Vector3 ret) { }

	public static bool get_invokeCollisionCallbacks() { }

	public static bool get_queriesHitBackfaces() { }

	public static bool get_reuseCollisionCallbacks() { }

	public static SimulationMode get_simulationMode() { }

	[StaticAccessor("PhysicsManager", 2)]
	internal static Component GetBodyByInstanceID(EntityId entityId) { }

	private static nint GetBodyByInstanceID_Injected(in EntityId entityId) { }

	[StaticAccessor("PhysicsManager", 2)]
	internal static Collider GetColliderByInstanceID(EntityId entityId) { }

	private static nint GetColliderByInstanceID_Injected(in EntityId entityId) { }

	private static Collision GetCollisionToReport(in ContactPairHeader header, in ContactPair pair, bool flipped) { }

	public static IntegrationInfo GetCurrentIntegrationInfo() { }

	[NativeMethod(IsThreadSafe = True)]
	private static void GetCurrentIntegrationInfo(out nint integration) { }

	public static void IgnoreCollision(Collider collider1, Collider collider2, bool ignore) { }

	[ExcludeFromDocs]
	public static void IgnoreCollision(Collider collider1, Collider collider2) { }

	private static void IgnoreCollision_Injected(nint collider1, nint collider2, bool ignore) { }

	[FreeFunction("Physics::RaycastAll")]
	private static RaycastHit[] Internal_RaycastAll(PhysicsScene physicsScene, Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static void Internal_RaycastAll_Injected(in PhysicsScene physicsScene, in Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction, out BlittableArrayWrapper ret) { }

	[NativeName("InterpolateBodies")]
	internal static void InterpolateBodies_Internal(PhysicsScene physicsScene) { }

	private static void InterpolateBodies_Internal_Injected(in PhysicsScene physicsScene) { }

	public static bool Linecast(Vector3 start, Vector3 end, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool Linecast(Vector3 start, Vector3 end, out RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[RequiredByNativeCode]
	private static void OnSceneContact(PhysicsScene scene, nint buffer, int count) { }

	[RequiredByNativeCode]
	private static void OnSceneContactModify(PhysicsScene scene, nint buffer, int count, bool isCCD) { }

	public static Collider[] OverlapBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[FreeFunction("Physics::OverlapBox")]
	private static Collider[] OverlapBox_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static Collider[] OverlapBox_Internal_Injected(in PhysicsScene physicsScene, in Vector3 center, in Vector3 halfExtents, in Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static Collider[] OverlapSphere(Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[FreeFunction("Physics::OverlapSphere")]
	private static Collider[] OverlapSphere_Internal(PhysicsScene physicsScene, Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static Collider[] OverlapSphere_Internal_Injected(in PhysicsScene physicsScene, in Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static int OverlapSphereNonAlloc(Vector3 position, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	private static void PhysXOnSceneContactModify(PhysicsScene scene, nint buffer, int count, bool isCCD) { }

	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance) { }

	[ExcludeFromDocs]
	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance) { }

	[ExcludeFromDocs]
	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask) { }

	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	[RequiredByNativeCode]
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	[ExcludeFromDocs]
	public static bool Raycast(Vector3 origin, Vector3 direction) { }

	public static bool Raycast(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	public static bool Raycast(Ray ray, float maxDistance, int layerMask) { }

	[ExcludeFromDocs]
	public static bool Raycast(Ray ray, float maxDistance) { }

	[ExcludeFromDocs]
	public static bool Raycast(Ray ray) { }

	[ExcludeFromDocs]
	public static bool Raycast(Ray ray, out RaycastHit hitInfo) { }

	[ExcludeFromDocs]
	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance) { }

	[ExcludeFromDocs]
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo) { }

	[ExcludeFromDocs]
	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	[ExcludeFromDocs]
	public static RaycastHit[] RaycastAll(Ray ray) { }

	[ExcludeFromDocs]
	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance) { }

	[ExcludeFromDocs]
	[RequiredByNativeCode]
	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask) { }

	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction) { }

	[ExcludeFromDocs]
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance) { }

	[ExcludeFromDocs]
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask) { }

	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results) { }

	[ExcludeFromDocs]
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results) { }

	[ExcludeFromDocs]
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance) { }

	[ExcludeFromDocs]
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask) { }

	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	[RequiredByNativeCode]
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask) { }

	[ExcludeFromDocs]
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance) { }

	private static void ReportContacts(ReadOnly<ContactPairHeader> array) { }

	[NativeName("ResetInterpolatedTransformPosition")]
	internal static void ResetInterpolationPoses_Internal(PhysicsScene physicsScene) { }

	private static void ResetInterpolationPoses_Internal_Injected(in PhysicsScene physicsScene) { }

	[StaticAccessor("PhysicsManager", 2)]
	private static void SendOnCollisionEnter(Component component, Collision collision) { }

	private static void SendOnCollisionEnter_Injected(nint component, Collision collision) { }

	[StaticAccessor("PhysicsManager", 2)]
	private static void SendOnCollisionExit(Component component, Collision collision) { }

	private static void SendOnCollisionExit_Injected(nint component, Collision collision) { }

	[StaticAccessor("PhysicsManager", 2)]
	private static void SendOnCollisionStay(Component component, Collision collision) { }

	private static void SendOnCollisionStay_Injected(nint component, Collision collision) { }

	public static void set_gravity(Vector3 value) { }

	private static void set_gravity_Injected(in Vector3 value) { }

	public static void set_queriesHitBackfaces(bool value) { }

	public static void set_simulationMode(SimulationMode value) { }

	[NativeName("Simulate")]
	internal static void Simulate_Internal(PhysicsScene physicsScene, float step, SimulationStage stages, SimulationOption options) { }

	private static void Simulate_Internal_Injected(in PhysicsScene physicsScene, float step, SimulationStage stages, SimulationOption options) { }

	[ExcludeFromDocs]
	public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocs]
	public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask) { }

	public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	public static void SyncTransforms() { }

}

