namespace Unity.U2D.Physics;

[IsReadOnly]
internal struct PhysicsTransformTweener
{
	[IsReadOnly]
	public struct JointThresholdCallbackTargets : IEquatable<T>
	{
		[IsReadOnly]
		public struct ContactEndTarget
		{
			private readonly ContactEndEvent m_EndEvent; //Field offset: 0x0

			public ContactEndEvent endEvent
			{
				 get { } //Length: 20
			}

			public IContactCallback shapeTargetA
			{
				 get { } //Length: 180
			}

			public IContactCallback shapeTargetB
			{
				 get { } //Length: 180
			}

			public ContactEndEvent get_endEvent() { }

			public IContactCallback get_shapeTargetA() { }

			public IContactCallback get_shapeTargetB() { }

		}

		private readonly PhysicsBuffer m_JointThresholdCallbackTargets; //Field offset: 0x0

		public ReadOnlySpan<JointThresholdTarget> jointThresholdCallbackTargets
		{
			 get { } //Length: 72
		}

		public void Dispose() { }

		public ReadOnlySpan<JointThresholdTarget> get_jointThresholdCallbackTargets() { }

	}

	private static TransformAccessArray[] s_WorldTransformAccessArrays; //Field offset: 0x0

	[RequiredByNativeCode]
	private static void CreateWorldTransformAccessArray(PhysicsWorld world, int capacity, int desiredJobCount) { }

	[RequiredByNativeCode]
	private static void DestroyWorldTransformAccessArray(PhysicsWorld world) { }

	internal static TransformAccessArray GetWorldTransformAccessArray(PhysicsWorld world) { }

	[RequiredByNativeCode]
	private static void WriteTransformTweens(bool syncInterpolation, PhysicsWorld world, float interpolationTime, float extrapolationTime, TransformWriteMode transformWriteMode, TransformTweenMode transformTweenMode, TransformPlane transformPlane, TransformPlaneCustom transformPlaneCustom, PhysicsBuffer transformWriteTweensBuffer) { }

	[RequiredByNativeCode]
	private static void WriteTransformTweensCustom(object transformWriteCallbackTarget, PhysicsWorld world, float interpolationTime, float extrapolationTime, TransformWriteMode transformWriteMode, TransformPlane transformPlane, TransformPlaneCustom transformPlaneCustom, PhysicsBuffer transformWriteTweensBuffer) { }

	private static void WriteTransformTweensTask(bool syncInterpolation, float interpolationTime, float extrapolationTime, TransformWriteMode transformWriteMode, TransformPlane transformPlane, ref TransformPlaneCustom transformPlaneCustom, ref NativeArray<TransformWriteTween> transformWriteTweens) { }

}

