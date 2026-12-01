namespace UnityEngine;

public sealed class LightProbes : Object
{
	private static Action lightProbesUpdated; //Field offset: 0x0
	private static Action tetrahedralizationCompleted; //Field offset: 0x8
	private static Action needsRetetrahedralization; //Field offset: 0x10

	public static void GetInterpolatedProbe(Vector3 position, Renderer renderer, out SphericalHarmonicsL2 probe) { }

	private static void GetInterpolatedProbe_Injected(in Vector3 position, nint renderer, out SphericalHarmonicsL2 probe) { }

	private static void Internal_CallLightProbesUpdatedFunction() { }

	private static void Internal_CallNeedsRetetrahedralizationFunction() { }

	private static void Internal_CallTetrahedralizationCompletedFunction() { }

}

