namespace UnityEngine.Experimental.Rendering;

[NativeHeader("Runtime/Camera/ReflectionProbes.h")]
internal class BuiltinRuntimeReflectionSystem : T, AlignOfHelper<UnsafeList<GPUDrivenSubMesh>>
{

	public BuiltinRuntimeReflectionSystem() { }

	[StaticAccessor("GetReflectionProbes()", Type = 0)]
	private static bool BuiltinUpdate() { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	[RequiredByNativeCode]
	private static BuiltinRuntimeReflectionSystem Internal_BuiltinRuntimeReflectionSystem_New() { }

	public bool TickRealtimeProbes() { }

}

