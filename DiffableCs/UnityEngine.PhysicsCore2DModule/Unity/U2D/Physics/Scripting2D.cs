namespace Unity.U2D.Physics;

internal static class Scripting2D
{
	public delegate WorldDefinitionChangeEventHandler
	{

		public WorldDefinitionChangeEventHandler(object object, nint method) { }

		public virtual void Invoke(PhysicsWorld world) { }

	}


	internal static PhysicsDistanceJointDefinition DistanceJoint_GetDefaultDefinition(bool useSettings) { }

	private static void DistanceJoint_GetDefaultDefinition_Injected(bool useSettings, out PhysicsDistanceJointDefinition ret) { }

	internal static PhysicsFixedJointDefinition FixedJoint_GetDefaultDefinition(bool useSettings) { }

	private static void FixedJoint_GetDefaultDefinition_Injected(bool useSettings, out PhysicsFixedJointDefinition ret) { }

	internal static PhysicsHingeJointDefinition HingeJoint_GetDefaultDefinition(bool useSettings) { }

	private static void HingeJoint_GetDefaultDefinition_Injected(bool useSettings, out PhysicsHingeJointDefinition ret) { }

	internal static bool PhysicsAABB_IsValid(PhysicsAABB aabb) { }

	private static bool PhysicsAABB_IsValid_Injected(in PhysicsAABB aabb) { }

	internal static BodyType PhysicsBody_GetBodyType(PhysicsBody body) { }

	private static BodyType PhysicsBody_GetBodyType_Injected(in PhysicsBody body) { }

	internal static object PhysicsBody_GetCallbackTarget(PhysicsBody body) { }

	private static object PhysicsBody_GetCallbackTarget_Injected(in PhysicsBody body) { }

	internal static PhysicsBodyDefinition PhysicsBody_GetDefaultDefinition(bool useSettings) { }

	private static void PhysicsBody_GetDefaultDefinition_Injected(bool useSettings, out PhysicsBodyDefinition ret) { }

	internal static bool PhysicsBody_IsValid(PhysicsBody body) { }

	private static bool PhysicsBody_IsValid_Injected(in PhysicsBody body) { }

	internal static PhysicsChainDefinition PhysicsChain_GetDefaultDefinition(bool useSettings) { }

	private static void PhysicsChain_GetDefaultDefinition_Injected(bool useSettings, out PhysicsChainDefinition ret) { }

	internal static bool PhysicsContactId_IsValid(ContactId contactId) { }

	private static bool PhysicsContactId_IsValid_Injected(in ContactId contactId) { }

	internal static void PhysicsCore2D_UnregisterTransformWatcher(Transform transform) { }

	private static void PhysicsCore2D_UnregisterTransformWatcher_Injected(nint transform) { }

	internal static PhysicsBuffer PhysicsGlobal_CalculateWorldTransformWrite(PhysicsWorld world, TransformPlane transformPlane, TransformPlaneCustom transformPlaneCustom, TransformWriteMode transformWriteMode, nint transformAccessArrayIntPtr) { }

	private static void PhysicsGlobal_CalculateWorldTransformWrite_Injected(in PhysicsWorld world, TransformPlane transformPlane, in TransformPlaneCustom transformPlaneCustom, TransformWriteMode transformWriteMode, nint transformAccessArrayIntPtr, out PhysicsBuffer ret) { }

	internal static bool PhysicsGlobal_GetAlwaysDrawWorlds() { }

	internal static int PhysicsGlobal_GetMaximumWorldsAllocated() { }

	internal static Object PhysicsGlobal_GetObject(EntityId entityId) { }

	private static nint PhysicsGlobal_GetObject_Injected(in EntityId entityId) { }

	internal static bool PhysicsGlobal_IsRenderingAllowed() { }

	internal static object PhysicsJoint_GetCallbackTarget(PhysicsJoint joint) { }

	private static object PhysicsJoint_GetCallbackTarget_Injected(in PhysicsJoint joint) { }

	internal static JointType PhysicsJoint_GetJointType(PhysicsJoint joint) { }

	private static JointType PhysicsJoint_GetJointType_Injected(in PhysicsJoint joint) { }

	internal static bool PhysicsJoint_IsValid(PhysicsJoint joint) { }

	private static bool PhysicsJoint_IsValid_Injected(in PhysicsJoint joint) { }

	internal static float PhysicsMath_Atan2(float y, float x) { }

	internal static float PhysicsMath_ToDegrees(float radians) { }

	internal static PhysicsRotate PhysicsRotate_CreateAngle(float angle) { }

	private static void PhysicsRotate_CreateAngle_Injected(float angle, out PhysicsRotate ret) { }

	internal static float PhysicsRotate_GetAngle(PhysicsRotate rotate) { }

	private static float PhysicsRotate_GetAngle_Injected(in PhysicsRotate rotate) { }

	internal static PhysicsRotate PhysicsRotate_IntegrateRotation(PhysicsRotate rotation, float deltaAngle) { }

	private static void PhysicsRotate_IntegrateRotation_Injected(in PhysicsRotate rotation, float deltaAngle, out PhysicsRotate ret) { }

	internal static bool PhysicsRotate_IsValid(PhysicsRotate rotation) { }

	private static bool PhysicsRotate_IsValid_Injected(in PhysicsRotate rotation) { }

	internal static object PhysicsShape_GetCallbackTarget(PhysicsShape shape) { }

	private static object PhysicsShape_GetCallbackTarget_Injected(in PhysicsShape shape) { }

	internal static PhysicsShapeDefinition PhysicsShape_GetDefaultDefinition(bool useSettings) { }

	private static void PhysicsShape_GetDefaultDefinition_Injected(bool useSettings, out PhysicsShapeDefinition ret) { }

	internal static SurfaceMaterial PhysicsShape_GetDefaultSurfaceMaterial(bool useSettings) { }

	private static void PhysicsShape_GetDefaultSurfaceMaterial_Injected(bool useSettings, out SurfaceMaterial ret) { }

	internal static ShapeType PhysicsShape_GetShapeType(PhysicsShape shape) { }

	private static ShapeType PhysicsShape_GetShapeType_Injected(in PhysicsShape shape) { }

	internal static bool PhysicsShape_IsValid(PhysicsShape shape) { }

	private static bool PhysicsShape_IsValid_Injected(in PhysicsShape shape) { }

	internal static void PhysicsWorld_DrawAllWorlds(PhysicsAABB drawAABB) { }

	private static void PhysicsWorld_DrawAllWorlds_Injected(in PhysicsAABB drawAABB) { }

	internal static BodyUpdateCallbackTargets PhysicsWorld_GetBodyUpdateCallbackTargets(PhysicsWorld world, Allocator allocator) { }

	private static void PhysicsWorld_GetBodyUpdateCallbackTargets_Injected(in PhysicsWorld world, Allocator allocator, out BodyUpdateCallbackTargets ret) { }

	internal static ContactCallbackTargets PhysicsWorld_GetContactCallbackTargets(PhysicsWorld world, Allocator allocator) { }

	private static void PhysicsWorld_GetContactCallbackTargets_Injected(in PhysicsWorld world, Allocator allocator, out ContactCallbackTargets ret) { }

	internal static PhysicsWorldDefinition PhysicsWorld_GetDefaultDefinition(bool useSettings) { }

	private static void PhysicsWorld_GetDefaultDefinition_Injected(bool useSettings, out PhysicsWorldDefinition ret) { }

	internal static JointThresholdCallbackTargets PhysicsWorld_GetJointThresholdCallbackTargets(PhysicsWorld world, Allocator allocator) { }

	private static void PhysicsWorld_GetJointThresholdCallbackTargets_Injected(in PhysicsWorld world, Allocator allocator, out JointThresholdCallbackTargets ret) { }

	internal static Material PhysicsWorld_GetRenderMaterial(string editorResourceName, string playerResourceName) { }

	private static nint PhysicsWorld_GetRenderMaterial_Injected(ref ManagedSpanWrapper editorResourceName, ref ManagedSpanWrapper playerResourceName) { }

	internal static TriggerCallbackTargets PhysicsWorld_GetTriggerCallbackTargets(PhysicsWorld world, Allocator allocator) { }

	private static void PhysicsWorld_GetTriggerCallbackTargets_Injected(in PhysicsWorld world, Allocator allocator, out TriggerCallbackTargets ret) { }

	internal static bool PhysicsWorld_IsValid(PhysicsWorld world) { }

	private static bool PhysicsWorld_IsValid_Injected(in PhysicsWorld world) { }

	internal static void PhysicsWorld_SetTransform(Transform transform, ref Vector3 position, ref Quaternion rotation, bool transformChangedEvent) { }

	private static void PhysicsWorld_SetTransform_Injected(nint transform, ref Vector3 position, ref Quaternion rotation, bool transformChangedEvent) { }

	internal static void PhysicsWorld_SetTransformAccess(ref TransformAccess access, ref Vector3 position, ref Quaternion rotation, bool transformChangedEvent) { }

	internal static void PhysicsWorld_SetTransformWriteTweens(PhysicsWorld world, ReadOnlySpan<TransformWriteTween> transformWriteTweens) { }

	private static void PhysicsWorld_SetTransformWriteTweens_Injected(in PhysicsWorld world, ref ManagedSpanWrapper transformWriteTweens) { }

	internal static PhysicsRelativeJointDefinition RelativeJoint_GetDefaultDefinition(bool useSettings) { }

	private static void RelativeJoint_GetDefaultDefinition_Injected(bool useSettings, out PhysicsRelativeJointDefinition ret) { }

	internal static PhysicsSliderJointDefinition SliderJoint_GetDefaultDefinition(bool useSettings) { }

	private static void SliderJoint_GetDefaultDefinition_Injected(bool useSettings, out PhysicsSliderJointDefinition ret) { }

	internal static PhysicsWheelJointDefinition WheelJoint_GetDefaultDefinition(bool useSettings) { }

	private static void WheelJoint_GetDefaultDefinition_Injected(bool useSettings, out PhysicsWheelJointDefinition ret) { }

}

