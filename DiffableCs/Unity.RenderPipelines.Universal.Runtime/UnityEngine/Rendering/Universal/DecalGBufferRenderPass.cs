namespace UnityEngine.Rendering.Universal;

internal class DecalGBufferRenderPass : ScriptableRenderPass
{
	private class PassData
	{
		internal DecalDrawGBufferSystem drawSystem; //Field offset: 0x10
		internal DecalScreenSpaceSettings settings; //Field offset: 0x18
		internal bool decalLayers; //Field offset: 0x20
		internal UniversalCameraData cameraData; //Field offset: 0x28
		internal RendererListHandle rendererList; //Field offset: 0x30

		public PassData() { }

	}

	[BurstCompile]
	public struct UpdateTransformsJob : AlignOfHelper<GPUComponentUpdate>
	{
		private static readonly quaternion k_MinusYtoZRotation; //Field offset: 0x0
		public NativeArray<float3> positions; //Field offset: 0x0
		public NativeArray<quaternion> rotations; //Field offset: 0x10
		public NativeArray<float3> scales; //Field offset: 0x20
		public NativeArray<bool> dirty; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<DecalScaleMode> scaleModes; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<float4x4> sizeOffsets; //Field offset: 0x50
		[WriteOnly]
		public NativeArray<float4x4> decalToWorlds; //Field offset: 0x60
		[WriteOnly]
		public NativeArray<float4x4> normalToWorlds; //Field offset: 0x70
		[WriteOnly]
		public NativeArray<BoundingSphere> boundingSpheres; //Field offset: 0x80
		public float minDistance; //Field offset: 0x90

		private static UpdateTransformsJob() { }

		private float DistanceBetweenQuaternions(quaternion a, quaternion b) { }

		public void Execute(int index, TransformAccess transform) { }

		private BoundingSphere GetDecalProjectBoundingSphere(Matrix4x4 decalToWorld) { }

	}

	private FilteringSettings m_FilteringSettings; //Field offset: 0x5C
	private List<ShaderTagId> m_ShaderTagIdList; //Field offset: 0x80
	private DecalDrawGBufferSystem m_DrawSystem; //Field offset: 0x88
	private DecalScreenSpaceSettings m_Settings; //Field offset: 0x90
	private DeferredLights m_DeferredLights; //Field offset: 0x98
	private bool m_DecalLayers; //Field offset: 0xA0

	public DecalGBufferRenderPass(DecalScreenSpaceSettings settings, DecalDrawGBufferSystem drawSystem, bool decalLayers) { }

	private static void ExecutePass(RasterCommandBuffer cmd, PassData passData, RendererList rendererList) { }

	private void InitPassData(UniversalCameraData cameraData, ref PassData passData) { }

	public override void OnCameraCleanup(CommandBuffer cmd) { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	internal void Setup(DeferredLights deferredLights) { }

}

