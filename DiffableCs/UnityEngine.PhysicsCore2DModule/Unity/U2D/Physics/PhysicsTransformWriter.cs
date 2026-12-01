namespace Unity.U2D.Physics;

internal struct PhysicsTransformWriter
{
	private struct WriteTransformTweensParallelJob : PlayFabRequestEvent<GetTreatmentAssignmentRequest>
	{
		public float interpolationTime; //Field offset: 0x0
		public float extrapolationTime; //Field offset: 0x4
		public TransformWriteMode transformWriteMode; //Field offset: 0x8
		public TransformPlane transformPlane; //Field offset: 0xC
		public TransformPlaneCustom transformPlaneCustom; //Field offset: 0x10
		public NativeArray<TransformWriteTween> transformWriteTweens; //Field offset: 0xC0
		public bool syncInterpolation; //Field offset: 0xD0

		public void Execute(int index, TransformAccess transformAccess) { }

	}


	private static void WriteTransformsSequentialTask(ref NativeArray<TransformWriteTween> transformWriteTweens, TransformPlane transformPlane, ref TransformPlaneCustom transformPlaneCustom, bool transformTweening, bool fastWrite2D) { }

	private static void WriteWorldTransforms(PhysicsWorld world, SimulationType simulationType, TransformWriteMode transformWriteMode, TransformPlane transformPlane, TransformPlaneCustom transfomPlaneCustom, TransformTweenMode transformTweenMode) { }

	private static void WriteWorldTransformsCustom(object transformWriteCallbackTarget, PhysicsWorld world, SimulationType simulationType, TransformWriteMode transformWriteMode, TransformPlane transformPlane, TransformPlaneCustom transfomPlaneCustom, TransformTweenMode transformTweenMode) { }

	private static void WriteWorldTransformsGetPhysicsTransformPose3D(TransformWriteTween transformWriteTween, TransformPlane transformPlane, TransformPlaneCustom transfomPlaneCustom, bool fast2D, out Vector3 position, out Quaternion rotation) { }

}

