namespace Unity.U2D.Physics;

internal static class PhysicsWorldRenderer
{
	private sealed class DrawerGroup : IEquatable<T>
	{
		private abstract class BaseDrawer : T
		{
			private bool m_Disposed; //Field offset: 0x10
			protected GraphicsBuffer m_GraphicsBuffer; //Field offset: 0x18
			protected IndirectDrawIndexedArgs[] m_CommandData; //Field offset: 0x20
			protected ComputeBuffer m_ElementBuffer; //Field offset: 0x28
			protected Material m_ShaderMaterial; //Field offset: 0x30
			protected MaterialPropertyBlock m_ShaderMaterialPropertyBlock; //Field offset: 0x38

			protected BaseDrawer() { }

			public void Dispose() { }

			public abstract void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, ref Matrix4x4 transformPlaneCustomMatrix) { }

		}

		private sealed class CapsuleGeometryDrawer : BaseDrawer
		{

			public CapsuleGeometryDrawer() { }

			public override void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, ref Matrix4x4 transformPlaneCustomMatrix) { }

		}

		private sealed class CircleGeometryDrawer : BaseDrawer
		{

			public CircleGeometryDrawer() { }

			public override void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, ref Matrix4x4 transformPlaneCustomMatrix) { }

		}

		private sealed class LineDrawer : BaseDrawer
		{

			public LineDrawer() { }

			public override void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, ref Matrix4x4 transformPlaneCustomMatrix) { }

		}

		private sealed class PolygonGeometryDrawer : BaseDrawer
		{

			public PolygonGeometryDrawer() { }

			public override void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, ref Matrix4x4 transformPlaneCustomMatrix) { }

		}

		private struct WriteTransformsParallelJob : IEquatable<T>
		{
			[ReadOnly]
			public NativeArray<TransformWriteTween> transformWriteTweens; //Field offset: 0x0
			[ReadOnly]
			public TransformPlane transformPlane; //Field offset: 0x10
			[ReadOnly]
			public TransformPlaneCustom transformPlaneCustom; //Field offset: 0x14
			[ReadOnly]
			public bool transformTweening; //Field offset: 0xC0
			[ReadOnly]
			public bool fastWrite2D; //Field offset: 0xC1

			public void Execute(int index, TransformAccess transformAccess) { }

		}

		private BaseDrawer[] m_Drawers; //Field offset: 0x10

		public bool isValid
		{
			 get { } //Length: 16
		}

		public DrawerGroup() { }

		public void Dispose() { }

		public void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, ref Matrix4x4 transformPlaneCustomMatrix) { }

		public bool get_isValid() { }

	}

	private sealed class PointDrawer : BaseDrawer
	{

		public PointDrawer() { }

		public override void Draw(CommandBuffer rendererCommandBuffer, ref DrawResults drawResults, float thickness, float fillAlpha, TransformPlane transformPlane, ref Matrix4x4 transformPlaneCustomMatrix) { }

	}

	private static readonly string s_RenderCommandBufferName; //Field offset: 0x0
	private static bool s_IsInitialized; //Field offset: 0x8
	private static bool s_UsingBIRP; //Field offset: 0x9
	private static CommandBuffer s_RendererCommandBuffer; //Field offset: 0x10
	private static DrawerGroup[] s_DrawerGroups; //Field offset: 0x18
	private static Mesh s_RenderMesh; //Field offset: 0x20
	private static int s_ElementBufferShaderProperty; //Field offset: 0x28
	private static int s_TransformPlaneShaderProperty; //Field offset: 0x2C
	private static int s_TransformPlaneMatrixShaderProperty; //Field offset: 0x30
	private static int s_ThicknessShaderProperty; //Field offset: 0x34
	private static int s_FillAlphaShaderProperty; //Field offset: 0x38

	private static PhysicsWorldRenderer() { }

	private static PhysicsAABB GetCameraViewAABB(Camera camera) { }

	private static Mesh GetMesh() { }

	[RequiredByNativeCode]
	private static void InitializeRendering() { }

	private static bool IsCameraTypeValid(Camera camera) { }

	private static void RenderWorlds_BIRP(Camera camera) { }

	private static void RenderWorlds_SRP(ScriptableRenderContext context, List<Camera> cameras) { }

	[RequiredByNativeCode]
	private static void SendDrawResults(bool isRenderingAllowed, bool alwaysDrawWorlds, PhysicsWorld physicsWorld, ref DrawResults drawResults, TransformPlane transformPlane, ref Matrix4x4 transformPlaneCustomMatrix, float thickness, float fillAlpha) { }

	[RequiredByNativeCode]
	private static void ShutdownRendering() { }

}

