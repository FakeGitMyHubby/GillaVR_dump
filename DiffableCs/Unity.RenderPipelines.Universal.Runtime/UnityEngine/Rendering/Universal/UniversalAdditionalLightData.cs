namespace UnityEngine.Rendering.Universal;

public class UniversalAdditionalLightData : MonoBehaviour, KeyValuePair<RenderGraphState, string>, T
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Camera> <>9__50_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <UpdateCameraStack>b__50_0(Camera cam) { }

	}

	public static readonly int AdditionalLightsShadowResolutionTierCustom; //Field offset: 0x0
	public static readonly int AdditionalLightsShadowResolutionTierLow; //Field offset: 0x4
	public static readonly int AdditionalLightsShadowResolutionTierMedium; //Field offset: 0x8
	public static readonly int AdditionalLightsShadowResolutionTierHigh; //Field offset: 0xC
	public static readonly int AdditionalLightsShadowDefaultResolutionTier; //Field offset: 0x10
	public static readonly int AdditionalLightsShadowDefaultCustomResolution; //Field offset: 0x14
	public static readonly int AdditionalLightsShadowMinimumResolution; //Field offset: 0x18
	private bool m_UsePipelineSettings; //Field offset: 0x20
	private Light m_Light; //Field offset: 0x28
	private int m_AdditionalLightsShadowResolutionTier; //Field offset: 0x30
	private bool m_CustomShadowLayers; //Field offset: 0x34
	private Vector2 m_LightCookieSize; //Field offset: 0x38
	private Vector2 m_LightCookieOffset; //Field offset: 0x40
	private SoftShadowQuality m_SoftShadowQuality; //Field offset: 0x48
	private RenderingLayerMask m_RenderingLayersMask; //Field offset: 0x4C
	private RenderingLayerMask m_ShadowRenderingLayersMask; //Field offset: 0x50
	private Version m_Version; //Field offset: 0x54
	private LightLayerEnum m_LightLayerMask; //Field offset: 0x58
	private LightLayerEnum m_ShadowLayerMask; //Field offset: 0x5C
	private uint m_RenderingLayers; //Field offset: 0x60
	private uint m_ShadowRenderingLayers; //Field offset: 0x64

	public int additionalLightsShadowResolutionTier
	{
		 get { } //Length: 8
		 set { } //Length: 180
	}

	public bool customShadowLayers
	{
		 get { } //Length: 8
		 set { } //Length: 28
	}

	internal Light light
	{
		 get { } //Length: 144
	}

	public Vector2 lightCookieOffset
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 lightCookieSize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LightLayerEnum lightLayerMask
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RenderingLayerMask renderingLayers
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public LightLayerEnum shadowLayerMask
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RenderingLayerMask shadowRenderingLayers
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public SoftShadowQuality softShadowQuality
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool usePipelineSettings
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static UniversalAdditionalLightData() { }

	public UniversalAdditionalLightData() { }

	public int get_additionalLightsShadowResolutionTier() { }

	public bool get_customShadowLayers() { }

	internal Light get_light() { }

	public Vector2 get_lightCookieOffset() { }

	public Vector2 get_lightCookieSize() { }

	public LightLayerEnum get_lightLayerMask() { }

	public RenderingLayerMask get_renderingLayers() { }

	public LightLayerEnum get_shadowLayerMask() { }

	public RenderingLayerMask get_shadowRenderingLayers() { }

	public SoftShadowQuality get_softShadowQuality() { }

	public bool get_usePipelineSettings() { }

	public void set_additionalLightsShadowResolutionTier(int value) { }

	public void set_customShadowLayers(bool value) { }

	public void set_lightCookieOffset(Vector2 value) { }

	public void set_lightCookieSize(Vector2 value) { }

	public void set_lightLayerMask(LightLayerEnum value) { }

	public void set_renderingLayers(RenderingLayerMask value) { }

	public void set_shadowLayerMask(LightLayerEnum value) { }

	public void set_shadowRenderingLayers(RenderingLayerMask value) { }

	public void set_softShadowQuality(SoftShadowQuality value) { }

	public void set_usePipelineSettings(bool value) { }

	private void SyncLightAndShadowLayers() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

