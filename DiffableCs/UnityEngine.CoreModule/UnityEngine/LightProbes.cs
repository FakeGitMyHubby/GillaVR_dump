namespace UnityEngine;

[NativeHeader("Runtime/Export/Graphics/Graphics.bindings.h")]
public sealed class LightProbes : Object
{
	[CompilerGenerated]
	private static Action lightProbesUpdated; //Field offset: 0x0
	[CompilerGenerated]
	private static Action tetrahedralizationCompleted; //Field offset: 0x8
	[CompilerGenerated]
	private static Action needsRetetrahedralization; //Field offset: 0x10

	[FreeFunction]
	public static void GetInterpolatedProbe(Vector3 position, Renderer renderer, out SphericalHarmonicsL2 probe) { }

	private static void GetInterpolatedProbe_Injected(in Vector3 position, nint renderer, out SphericalHarmonicsL2 probe) { }

	[RequiredByNativeCode]
	private static void Internal_CallLightProbesUpdatedFunction() { }

	[RequiredByNativeCode]
	private static void Internal_CallNeedsRetetrahedralizationFunction() { }

	[RequiredByNativeCode]
	private static void Internal_CallTetrahedralizationCompletedFunction() { }

}

