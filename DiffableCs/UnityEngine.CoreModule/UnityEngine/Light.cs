namespace UnityEngine;

[NativeHeader("Runtime/Export/Graphics/Light.bindings.h")]
[RequireComponent(typeof(Transform))]
public sealed class Light : Behaviour
{

	public Vector2 areaSize
	{
		 get { } //Length: 136
	}

	public LightBakingOutput bakingOutput
	{
		 get { } //Length: 164
	}

	public float bounceIntensity
	{
		 get { } //Length: 120
	}

	public Color color
	{
		 get { } //Length: 148
		 set { } //Length: 144
	}

	public float colorTemperature
	{
		 get { } //Length: 120
	}

	public Texture cookie
	{
		 get { } //Length: 148
	}

	public Vector2 cookieSize2D
	{
		 get { } //Length: 136
	}

	public float dilatedRange
	{
		 get { } //Length: 120
	}

	public bool enableSpotReflector
	{
		 get { } //Length: 120
	}

	public float innerSpotAngle
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public float intensity
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public float luxAtDistance
	{
		 get { } //Length: 120
	}

	public float range
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public int renderingLayerMask
	{
		 set { } //Length: 128
	}

	public LightRenderMode renderMode
	{
		[FreeFunction("Light_Bindings::SetRenderMode", HasExplicitThis = True, ThrowsException = True)]
		 set { } //Length: 128
	}

	public float shadowBias
	{
		 get { } //Length: 120
	}

	public float shadowNearPlane
	{
		 get { } //Length: 120
	}

	public float shadowNormalBias
	{
		 get { } //Length: 120
	}

	public LightShadowResolution shadowResolution
	{
		 get { } //Length: 4
	}

	private LightShadowResolution ShadowResolution
	{
		 get { } //Length: 120
	}

	public LightShadows shadows
	{
		[NativeMethod("GetShadowType")]
		 get { } //Length: 120
		[FreeFunction("Light_Bindings::SetShadowType", HasExplicitThis = True, ThrowsException = True)]
		 set { } //Length: 128
	}

	public float shadowStrength
	{
		 get { } //Length: 120
	}

	public float spotAngle
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	[NativeProperty("LightType")]
	public LightType type
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool useColorTemperature
	{
		 get { } //Length: 120
	}

	public Light() { }

	public Vector2 get_areaSize() { }

	private static void get_areaSize_Injected(nint _unity_self, out Vector2 ret) { }

	public LightBakingOutput get_bakingOutput() { }

	private static void get_bakingOutput_Injected(nint _unity_self, out LightBakingOutput ret) { }

	public float get_bounceIntensity() { }

	private static float get_bounceIntensity_Injected(nint _unity_self) { }

	public Color get_color() { }

	private static void get_color_Injected(nint _unity_self, out Color ret) { }

	public float get_colorTemperature() { }

	private static float get_colorTemperature_Injected(nint _unity_self) { }

	public Texture get_cookie() { }

	private static nint get_cookie_Injected(nint _unity_self) { }

	public Vector2 get_cookieSize2D() { }

	private static void get_cookieSize2D_Injected(nint _unity_self, out Vector2 ret) { }

	public float get_dilatedRange() { }

	private static float get_dilatedRange_Injected(nint _unity_self) { }

	public bool get_enableSpotReflector() { }

	private static bool get_enableSpotReflector_Injected(nint _unity_self) { }

	public float get_innerSpotAngle() { }

	private static float get_innerSpotAngle_Injected(nint _unity_self) { }

	public float get_intensity() { }

	private static float get_intensity_Injected(nint _unity_self) { }

	public float get_luxAtDistance() { }

	private static float get_luxAtDistance_Injected(nint _unity_self) { }

	public float get_range() { }

	private static float get_range_Injected(nint _unity_self) { }

	public float get_shadowBias() { }

	private static float get_shadowBias_Injected(nint _unity_self) { }

	public float get_shadowNearPlane() { }

	private static float get_shadowNearPlane_Injected(nint _unity_self) { }

	public float get_shadowNormalBias() { }

	private static float get_shadowNormalBias_Injected(nint _unity_self) { }

	public LightShadowResolution get_shadowResolution() { }

	private LightShadowResolution get_ShadowResolution() { }

	private static LightShadowResolution get_ShadowResolution_Injected(nint _unity_self) { }

	[NativeMethod("GetShadowType")]
	public LightShadows get_shadows() { }

	private static LightShadows get_shadows_Injected(nint _unity_self) { }

	public float get_shadowStrength() { }

	private static float get_shadowStrength_Injected(nint _unity_self) { }

	public float get_spotAngle() { }

	private static float get_spotAngle_Injected(nint _unity_self) { }

	public LightType get_type() { }

	private static LightType get_type_Injected(nint _unity_self) { }

	public bool get_useColorTemperature() { }

	private static bool get_useColorTemperature_Injected(nint _unity_self) { }

	public void set_color(Color value) { }

	private static void set_color_Injected(nint _unity_self, in Color value) { }

	public void set_innerSpotAngle(float value) { }

	private static void set_innerSpotAngle_Injected(nint _unity_self, float value) { }

	public void set_intensity(float value) { }

	private static void set_intensity_Injected(nint _unity_self, float value) { }

	public void set_range(float value) { }

	private static void set_range_Injected(nint _unity_self, float value) { }

	public void set_renderingLayerMask(int value) { }

	private static void set_renderingLayerMask_Injected(nint _unity_self, int value) { }

	[FreeFunction("Light_Bindings::SetRenderMode", HasExplicitThis = True, ThrowsException = True)]
	public void set_renderMode(LightRenderMode value) { }

	private static void set_renderMode_Injected(nint _unity_self, LightRenderMode value) { }

	[FreeFunction("Light_Bindings::SetShadowType", HasExplicitThis = True, ThrowsException = True)]
	public void set_shadows(LightShadows value) { }

	private static void set_shadows_Injected(nint _unity_self, LightShadows value) { }

	public void set_spotAngle(float value) { }

	private static void set_spotAngle_Injected(nint _unity_self, float value) { }

	public void set_type(LightType value) { }

	private static void set_type_Injected(nint _unity_self, LightType value) { }

}

