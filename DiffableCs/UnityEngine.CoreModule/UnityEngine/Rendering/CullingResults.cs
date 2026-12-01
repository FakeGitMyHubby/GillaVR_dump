namespace UnityEngine.Rendering;

public struct CullingResults : KeyValuePair<ValueTuple<uint, uint>, uint>
{
	internal nint ptr; //Field offset: 0x0
	private CullingAllocationInfo* m_AllocationInfo; //Field offset: 0x8

	public int lightAndReflectionProbeIndexCount
	{
		 get { } //Length: 120
	}

	public NativeArray<VisibleLight> visibleLights
	{
		 get { } //Length: 92
	}

	public NativeArray<VisibleReflectionProbe> visibleReflectionProbes
	{
		 get { } //Length: 92
	}

	public bool ComputeDirectionalShadowMatricesAndCullingPrimitives(int activeLightIndex, int splitIndex, int splitCount, Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	private static bool ComputeDirectionalShadowMatricesAndCullingPrimitives(nint cullingResultsPtr, int activeLightIndex, int splitIndex, int splitCount, Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	private static bool ComputeDirectionalShadowMatricesAndCullingPrimitives_Injected(nint cullingResultsPtr, int activeLightIndex, int splitIndex, int splitCount, in Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	public bool ComputePointShadowMatricesAndCullingPrimitives(int activeLightIndex, CubemapFace cubemapFace, float fovBias, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	private static bool ComputePointShadowMatricesAndCullingPrimitives(nint cullingResultsPtr, int activeLightIndex, CubemapFace cubemapFace, float fovBias, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	private static bool ComputeSpotShadowMatricesAndCullingPrimitives(nint cullingResultsPtr, int activeLightIndex, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	public bool ComputeSpotShadowMatricesAndCullingPrimitives(int activeLightIndex, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData) { }

	public override bool Equals(object obj) { }

	public bool Equals(CullingResults other) { }

	private static void FillLightAndReflectionProbeIndices(nint cullingResultsPtr, ComputeBuffer computeBuffer) { }

	public void FillLightAndReflectionProbeIndices(ComputeBuffer computeBuffer) { }

	private static void FillLightAndReflectionProbeIndices_Injected(nint cullingResultsPtr, nint computeBuffer) { }

	private static void FillLightIndexMap(nint cullingResultsPtr, nint indexMapPtr, int indexMapSize) { }

	public int get_lightAndReflectionProbeIndexCount() { }

	public NativeArray<VisibleLight> get_visibleLights() { }

	public NativeArray<VisibleReflectionProbe> get_visibleReflectionProbes() { }

	public override int GetHashCode() { }

	private static int GetLightIndexCount(nint cullingResultsPtr) { }

	public NativeArray<int> GetLightIndexMap(Allocator allocator) { }

	private static int GetLightIndexMapSize(nint cullingResultsPtr) { }

	private NativeArray<T> GetNativeArray(void* dataPointer, int length) { }

	private static int GetReflectionProbeIndexCount(nint cullingResultsPtr) { }

	public bool GetShadowCasterBounds(int lightIndex, out Bounds outBounds) { }

	private static bool GetShadowCasterBounds(nint cullingResultsPtr, int lightIndex, out Bounds bounds) { }

	public static bool op_Equality(CullingResults left, CullingResults right) { }

	public void SetLightIndexMap(NativeArray<int> lightIndexMap) { }

	private static void SetLightIndexMap(nint cullingResultsPtr, nint indexMapPtr, int indexMapSize) { }

}

