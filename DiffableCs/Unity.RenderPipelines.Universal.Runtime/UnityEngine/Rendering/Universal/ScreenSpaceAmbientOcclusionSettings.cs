namespace UnityEngine.Rendering.Universal;

internal class ScreenSpaceAmbientOcclusionSettings
{
	internal enum AOMethodOptions : int
	{
		BlueNoise = null,
		InterleavedGradient = null,
	}

	internal enum AOSampleOption : int
	{
		High = null,
		Medium = null,
		Low = null,
	}

	public class CustomCameraSettings
	{
		public bool overrideCamera; //Field offset: 0x10
		public bool restoreCamera; //Field offset: 0x11
		public Vector4 offset; //Field offset: 0x14
		public float cameraFieldOfView; //Field offset: 0x24

		public CustomCameraSettings() { }

	}

	internal enum DepthSource : int
	{
		Depth = null,
		DepthNormals = null,
	}

	internal enum NormalQuality : int
	{
		Low = null,
		Medium = null,
		High = null,
	}

	internal AOMethodOptions AOMethod; //Field offset: 0x10
	internal bool Downsample; //Field offset: 0x14
	internal bool AfterOpaque; //Field offset: 0x15
	internal DepthSource Source; //Field offset: 0x18
	internal NormalQuality NormalSamples; //Field offset: 0x1C
	internal float Intensity; //Field offset: 0x20
	internal float DirectLightingStrength; //Field offset: 0x24
	internal float Radius; //Field offset: 0x28
	internal AOSampleOption Samples; //Field offset: 0x2C
	internal BlurQualityOptions BlurQuality; //Field offset: 0x30
	internal float Falloff; //Field offset: 0x34
	internal int SampleCount; //Field offset: 0x38

	public ScreenSpaceAmbientOcclusionSettings() { }

}

