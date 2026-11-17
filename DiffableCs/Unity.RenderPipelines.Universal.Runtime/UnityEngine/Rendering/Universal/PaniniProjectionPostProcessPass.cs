namespace UnityEngine.Rendering.Universal;

internal sealed class PaniniProjectionPostProcessPass : PostProcessPass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<MotionBlurPassData, RasterGraphContext> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__6_0(MotionBlurPassData data, RasterGraphContext context) { }

	}

	private class PaniniProjectionPassData
	{
		internal Material material; //Field offset: 0x10
		internal TextureHandle sourceTexture; //Field offset: 0x18
		internal Vector4 paniniParams; //Field offset: 0x28
		internal bool isPaniniGeneric; //Field offset: 0x38

		public PaniniProjectionPassData() { }

	}

	public static class ShaderConstants
	{
		public static readonly int _Params; //Field offset: 0x0

		private static ShaderConstants() { }

	}

	public const string k_TargetName = null; //Field offset: 0x0
	private Material m_Material; //Field offset: 0x68
	private bool m_IsValid; //Field offset: 0x70

	public PaniniProjectionPostProcessPass(Shader shader) { }

	public static Vector2 CalcCropExtents(float fieldOfView, float d, int width, int height) { }

	public static Vector2 CalcViewExtents(float fieldOfView, int width, int height) { }

	public override void Dispose() { }

	public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

}

