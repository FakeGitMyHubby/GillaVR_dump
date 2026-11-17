namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[StaticAccessor("GeometryUtilityScripting", 2)]
public sealed class GeometryUtility
{

	public static void CalculateFrustumPlanes(Camera camera, Plane[] planes) { }

	public static void CalculateFrustumPlanes(in Matrix4x4 worldToProjectionMatrix, Span<Plane> planes) { }

	public static void CalculateFrustumPlanes(Matrix4x4 worldToProjectionMatrix, Plane[] planes) { }

	[NativeName("ExtractPlanes")]
	private static void Internal_ExtractPlanes(Span<Plane> planes, in Matrix4x4 worldToProjectionMatrix) { }

	private static void Internal_ExtractPlanes_Injected(ref ManagedSpanWrapper planes, in Matrix4x4 worldToProjectionMatrix) { }

	[NativeName("TestPlanesAABB")]
	private static bool Internal_TestPlanesAABB(ReadOnlySpan<Plane> planes, in Bounds bounds) { }

	private static bool Internal_TestPlanesAABB_Injected(ref ManagedSpanWrapper planes, in Bounds bounds) { }

	public static bool TestPlanesAABB(Plane[] planes, Bounds bounds) { }

}

