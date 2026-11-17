namespace UnityEngine.Rendering;

internal struct IndirectBufferContext
{
	internal static class SetupCullingJobInput_000001D7$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static void Invoke(float lodBias, float meshLodThreshold, BatchCullingContext* context, ReceiverPlanes* receiverPlanes, ReceiverSphereCuller* receiverSphereCuller, FrustumPlaneCuller* frustumPlaneCuller, float* screenRelativeMetric, float* meshLodConstant) { }

	}

	public JobHandle cullingJobHandle; //Field offset: 0x0
	public BufferState bufferState; //Field offset: 0x10
	public int occluderVersion; //Field offset: 0x14
	public int subviewMask; //Field offset: 0x18

	public IndirectBufferContext(JobHandle cullingJobHandle) { }

	public bool Matches(BufferState bufferState, int occluderVersion, int subviewMask) { }

}

