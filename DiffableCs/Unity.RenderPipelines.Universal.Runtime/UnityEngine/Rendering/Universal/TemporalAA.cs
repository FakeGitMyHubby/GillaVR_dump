namespace UnityEngine.Rendering.Universal;

public static class TemporalAA
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public string path; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <GetEnumFromPath>b__0(string m) { }

	}

	internal delegate JitterFunc
	{

		public JitterFunc(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(int frameIndex, out Vector2 jitter, out bool allowScaling, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(out Vector2 jitter, out bool allowScaling, IAsyncResult result) { }

		public virtual void Invoke(int frameIndex, out Vector2 jitter, out bool allowScaling) { }

	}

	public struct Settings
	{
		[FormerlySerializedAs("quality")]
		[SerializeField]
		internal TemporalAAQuality m_Quality; //Field offset: 0x0
		[FormerlySerializedAs("frameInfluence")]
		[SerializeField]
		internal float m_FrameInfluence; //Field offset: 0x4
		[FormerlySerializedAs("jitterScale")]
		[SerializeField]
		internal float m_JitterScale; //Field offset: 0x8
		[FormerlySerializedAs("mipBias")]
		[SerializeField]
		internal float m_MipBias; //Field offset: 0xC
		[FormerlySerializedAs("varianceClampScale")]
		[SerializeField]
		internal float m_VarianceClampScale; //Field offset: 0x10
		[FormerlySerializedAs("contrastAdaptiveSharpening")]
		[SerializeField]
		internal float m_ContrastAdaptiveSharpening; //Field offset: 0x14
		internal int resetHistoryFrames; //Field offset: 0x18
		internal int jitterFrameCountOffset; //Field offset: 0x1C

		public float baseBlendFactor
		{
			 get { } //Length: 16
			 set { } //Length: 44
		}

		public float contrastAdaptiveSharpening
		{
			 get { } //Length: 8
			 set { } //Length: 40
		}

		public float jitterScale
		{
			 get { } //Length: 8
			 set { } //Length: 40
		}

		public float mipBias
		{
			 get { } //Length: 8
			 set { } //Length: 32
		}

		public TemporalAAQuality quality
		{
			 get { } //Length: 8
			 set { } //Length: 24
		}

		public float varianceClampScale
		{
			 get { } //Length: 8
			 set { } //Length: 44
		}

		public static Settings Create() { }

		public float get_baseBlendFactor() { }

		public float get_contrastAdaptiveSharpening() { }

		public float get_jitterScale() { }

		public float get_mipBias() { }

		public TemporalAAQuality get_quality() { }

		public float get_varianceClampScale() { }

		public void set_baseBlendFactor(float value) { }

		public void set_contrastAdaptiveSharpening(float value) { }

		public void set_jitterScale(float value) { }

		public void set_mipBias(float value) { }

		public void set_quality(TemporalAAQuality value) { }

		public void set_varianceClampScale(float value) { }

	}

	internal static class ShaderConstants
	{
		public static readonly int _TaaAccumulationTex; //Field offset: 0x0
		public static readonly int _TaaMotionVectorTex; //Field offset: 0x4
		public static readonly int _TaaFilterWeights; //Field offset: 0x8
		public static readonly int _TaaFrameInfluence; //Field offset: 0xC
		public static readonly int _TaaVarianceClampScale; //Field offset: 0x10
		public static readonly int _CameraDepthTexture; //Field offset: 0x14

		private static ShaderConstants() { }

	}

	internal static class ShaderKeywords
	{
		public static readonly string TAA_LOW_PRECISION_SOURCE; //Field offset: 0x0

		private static ShaderKeywords() { }

	}

	private class TaaPassData
	{
		internal TextureHandle dstTex; //Field offset: 0x10
		internal TextureHandle srcColorTex; //Field offset: 0x20
		internal TextureHandle srcDepthTex; //Field offset: 0x30
		internal TextureHandle srcMotionVectorTex; //Field offset: 0x40
		internal TextureHandle srcTaaAccumTex; //Field offset: 0x50
		internal Material material; //Field offset: 0x60
		internal int passIndex; //Field offset: 0x68
		internal float taaFrameInfluence; //Field offset: 0x6C
		internal float taaVarianceClampScale; //Field offset: 0x70
		internal float[] taaFilterWeights; //Field offset: 0x78
		internal bool taaLowPrecisionSource; //Field offset: 0x80
		internal bool taaAlphaOutput; //Field offset: 0x81

		public TaaPassData() { }

	}

	internal static JitterFunc s_JitterFunc; //Field offset: 0x0
	private static readonly Vector2[] taaFilterOffsets; //Field offset: 0x8
	private static readonly float[] taaFilterWeights; //Field offset: 0x10
	internal static GraphicsFormat[] AccumulationFormatList; //Field offset: 0x18
	private static uint s_warnCounter; //Field offset: 0x20

	private static TemporalAA() { }

	internal static float[] CalculateFilterWeights(ref Settings settings) { }

	internal static void CalculateJitter(int frameIndex, out Vector2 jitter, out bool allowScaling) { }

	internal static Matrix4x4 CalculateJitterMatrix(UniversalCameraData cameraData, JitterFunc jitterFunc) { }

	internal static int CalculateTaaFrameIndex(ref Settings settings) { }

	internal static void Render(RenderGraph renderGraph, Material taaMaterial, UniversalCameraData cameraData, in TextureHandle srcColor, in TextureHandle srcDepth, in TextureHandle srcMotionVectors, in TextureHandle dstColor) { }

	internal static RenderTextureDescriptor TemporalAADescFromCameraDesc(ref RenderTextureDescriptor cameraDesc) { }

	internal static string ValidateAndWarn(UniversalCameraData cameraData, bool isSTPRequested = null) { }

}

