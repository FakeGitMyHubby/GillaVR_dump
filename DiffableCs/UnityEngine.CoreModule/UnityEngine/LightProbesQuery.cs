namespace UnityEngine;

[NativeContainer]
[NativeHeader("Runtime/Camera/RenderLoops/LightProbeContext.h")]
[StaticAccessor("LightProbeContextWrapper", 2)]
public struct LightProbesQuery : Action<byte[], Exception, AsyncOperation>
{
	public delegate DisplaysUpdatedDelegate
	{

		public DisplaysUpdatedDelegate(object object, nint method) { }

		public virtual void Invoke() { }

	}

	[NativeContainer]
	internal struct LightProbesQueryDispose
	{
		[NativeDisableUnsafePtrRestriction]
		internal nint m_LightProbeContextWrapper; //Field offset: 0x0

		public void Dispose() { }

	}

	[NativeDisableUnsafePtrRestriction]
	internal nint m_LightProbeContextWrapper; //Field offset: 0x0
	internal Allocator m_AllocatorLabel; //Field offset: 0x8

	public LightProbesQuery(Allocator allocator) { }

	public void CalculateInterpolatedLightAndOcclusionProbes(NativeArray<Vector3> positions, NativeArray<int> tetrahedronIndices, NativeArray<SphericalHarmonicsL2> lightProbes, NativeArray<Vector4> occlusionProbes) { }

	[NativeMethod(IsThreadSafe = True)]
	private static void CalculateInterpolatedLightAndOcclusionProbes(nint lightProbeContextWrapper, nint positions, nint tetrahedronIndices, nint lightProbes, nint occlusionProbes, int count) { }

	private static nint Create() { }

	[NativeMethod(IsThreadSafe = True)]
	private static void Destroy(nint lightProbeContextWrapper) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle inputDeps) { }

}

