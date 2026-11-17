namespace UnityEngine.XR.OpenXR.Features;

public class FoveatedRenderingFeature : OpenXRFeature
{
	public const string featureId = null; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <isSubsampledLayoutEnabled>k__BackingField; //Field offset: 0x0
	private const string Library = null; //Field offset: 0x0
	[SerializeField]
	private bool enableSubsampledLayout; //Field offset: 0x69

	public static bool isSubsampledLayoutEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 80
	}

	public FoveatedRenderingFeature() { }

	[CompilerGenerated]
	public static bool get_isSubsampledLayoutEnabled() { }

	protected internal override nint HookGetInstanceProcAddr(nint func) { }

	internal static bool Internal_Unity_GetUseFoveatedRenderingLegacyMode() { }

	private static nint Internal_Unity_intercept_xrGetInstanceProcAddr(nint func) { }

	private static XrResult Internal_Unity_MetaSetSubsampledLayout(bool enableSubsampling) { }

	private static void Internal_Unity_SetUseFoveatedRenderingLegacyMode(bool value) { }

	protected internal override bool OnInstanceCreate(ulong instance) { }

	[CompilerGenerated]
	private static void set_isSubsampledLayoutEnabled(bool value) { }

	public static bool TrySetSubsampledLayoutEnabled(bool enableSubsampling) { }

}

