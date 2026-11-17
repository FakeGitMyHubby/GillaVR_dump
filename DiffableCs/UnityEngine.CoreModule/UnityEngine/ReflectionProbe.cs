namespace UnityEngine;

[NativeHeader("Runtime/Camera/ReflectionProbes.h")]
public sealed class ReflectionProbe : Behaviour
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(CullingGroup cullingGroup) { }

	}

	[CompilerGenerated]
	private static Action<ReflectionProbe, ReflectionProbeEvent> reflectionProbeChanged; //Field offset: 0x0
	internal static Action<Texture> s_DefaultReflectionTexture; //Field offset: 0x8

	[StaticAccessor("GetReflectionProbes()")]
	public static Texture defaultTexture
	{
		 get { } //Length: 96
	}

	[StaticAccessor("GetReflectionProbes()")]
	public static Vector4 defaultTextureHDRDecodeValues
	{
		 get { } //Length: 72
	}

	public ReflectionProbeMode mode
	{
		 get { } //Length: 120
	}

	public ReflectionProbeRefreshMode refreshMode
	{
		 get { } //Length: 120
	}

	public Texture texture
	{
		 get { } //Length: 148
	}

	[RequiredByNativeCode]
	private static void CallReflectionProbeEvent(ReflectionProbe probe, ReflectionProbeEvent probeEvent) { }

	[RequiredByNativeCode]
	private static void CallSetDefaultReflection(Texture defaultReflectionCubemap) { }

	public static Texture get_defaultTexture() { }

	private static nint get_defaultTexture_Injected() { }

	public static Vector4 get_defaultTextureHDRDecodeValues() { }

	private static void get_defaultTextureHDRDecodeValues_Injected(out Vector4 ret) { }

	public ReflectionProbeMode get_mode() { }

	private static ReflectionProbeMode get_mode_Injected(nint _unity_self) { }

	public ReflectionProbeRefreshMode get_refreshMode() { }

	private static ReflectionProbeRefreshMode get_refreshMode_Injected(nint _unity_self) { }

	public Texture get_texture() { }

	private static nint get_texture_Injected(nint _unity_self) { }

}

