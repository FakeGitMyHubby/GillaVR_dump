namespace UnityEngine.Rendering.Universal;

internal static class PlatformAutoDetect
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Camera> <>9__56_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__138_0(Light[] requests, NativeArray<LightDataGI> lightsOutput) { }

		internal int <.ctor>b__56_0(Camera camera1, Camera camera2) { }

	}

	private sealed class PlatformDetectionCache
	{
		public readonly bool isXRMobile; //Field offset: 0x10
		public readonly bool isShaderAPIMobileDefined; //Field offset: 0x11
		public readonly bool isSwitch; //Field offset: 0x12
		public readonly bool isSwitch2; //Field offset: 0x13
		public readonly bool isRunningOnPowerVRGPU; //Field offset: 0x14
		public readonly bool hasRenderToR32F; //Field offset: 0x15

		public PlatformDetectionCache() { }

	}

	private static readonly Lazy<PlatformDetectionCache> platformCache; //Field offset: 0x0
	private static List<XRDisplaySubsystem> displaySubsystemList; //Field offset: 0x8

	internal static bool hasRenderToR32F
	{
		 get { } //Length: 132
	}

	internal static bool isRunningOnPowerVRGPU
	{
		 get { } //Length: 132
	}

	internal static bool isShaderAPIMobileDefined
	{
		 get { } //Length: 132
	}

	internal static bool isSwitch
	{
		 get { } //Length: 132
	}

	internal static bool isSwitch2
	{
		 get { } //Length: 132
	}

	internal static bool isXRMobile
	{
		 get { } //Length: 132
	}

	private static PlatformAutoDetect() { }

	internal static bool get_hasRenderToR32F() { }

	internal static bool get_isRunningOnPowerVRGPU() { }

	internal static bool get_isShaderAPIMobileDefined() { }

	internal static bool get_isSwitch() { }

	internal static bool get_isSwitch2() { }

	internal static bool get_isXRMobile() { }

	internal static void Initialize() { }

	private static bool IsRunningXRMobile() { }

	internal static ShEvalMode ShAutoDetect(ShEvalMode mode) { }

}

