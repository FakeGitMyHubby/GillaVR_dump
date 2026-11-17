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

	[SerializeField]
	internal AOMethodOptions AOMethod; //Field offset: 0x10
	[SerializeField]
	internal bool Downsample; //Field offset: 0x14
	[SerializeField]
	internal bool AfterOpaque; //Field offset: 0x15
	[SerializeField]
	internal DepthSource Source; //Field offset: 0x18
	[SerializeField]
	internal NormalQuality NormalSamples; //Field offset: 0x1C
	[SerializeField]
	internal float Intensity; //Field offset: 0x20
	[SerializeField]
	internal float DirectLightingStrength; //Field offset: 0x24
	[SerializeField]
	internal float Radius; //Field offset: 0x28
	[SerializeField]
	internal AOSampleOption Samples; //Field offset: 0x2C
	[SerializeField]
	internal BlurQualityOptions BlurQuality; //Field offset: 0x30
	[SerializeField]
	internal float Falloff; //Field offset: 0x34
	[SerializeField]
	internal int SampleCount; //Field offset: 0x38

	public ScreenSpaceAmbientOcclusionSettings() { }

}

