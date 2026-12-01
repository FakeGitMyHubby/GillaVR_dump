namespace UnityEngine.Rendering;

internal static class InstanceCullerBurst
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<InstanceOcclusionTestPassData, ComputeGraphContext> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <InstanceOcclusionTest>b__28_0(InstanceOcclusionTestPassData data, ComputeGraphContext context) { }

	}

	internal delegate SetupCullingJobInput_000001D7$PostfixBurstDelegate
	{

		public SetupCullingJobInput_000001D7$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

		public virtual IAsyncResult BeginInvoke(float lodBias, float meshLodThreshold, BatchCullingContext* context, ReceiverPlanes* receiverPlanes, ReceiverSphereCuller* receiverSphereCuller, FrustumPlaneCuller* frustumPlaneCuller, float* screenRelativeMetric, float* meshLodConstant, AsyncCallback unnamed_param_8, object unnamed_param_9) { }

		public virtual void EndInvoke(IAsyncResult unnamed_param_0) { }

		public virtual void Invoke(float lodBias, float meshLodThreshold, BatchCullingContext* context, ReceiverPlanes* receiverPlanes, ReceiverSphereCuller* receiverSphereCuller, FrustumPlaneCuller* frustumPlaneCuller, float* screenRelativeMetric, float* meshLodConstant) { }

	}


	public static void SetupCullingJobInput(float lodBias, float meshLodThreshold, BatchCullingContext* context, ReceiverPlanes* receiverPlanes, ReceiverSphereCuller* receiverSphereCuller, FrustumPlaneCuller* frustumPlaneCuller, float* screenRelativeMetric, float* meshLodConstant) { }

	internal static void SetupCullingJobInput$BurstManaged(float lodBias, float meshLodThreshold, BatchCullingContext* context, ReceiverPlanes* receiverPlanes, ReceiverSphereCuller* receiverSphereCuller, FrustumPlaneCuller* frustumPlaneCuller, float* screenRelativeMetric, float* meshLodConstant) { }

}

