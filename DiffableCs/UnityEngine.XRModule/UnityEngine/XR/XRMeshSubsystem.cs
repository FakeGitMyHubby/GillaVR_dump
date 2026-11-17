namespace UnityEngine.XR;

[NativeConditional("ENABLE_XR")]
[NativeHeader("Modules/XR/Subsystems/Meshing/XRMeshingSubsystem.h")]
[NativeHeader("Modules/XR/XRPrefix.h")]
[UsedByNativeCode]
public class XRMeshSubsystem
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(XRDisplaySubsystem xrDisplaySubsystem) { }

	}


	public XRMeshSubsystem() { }

	[NativeMethod]
	private static MeshGenerationResult GetMeshGenerationResult(nint resultPtr) { }

	private static void GetMeshGenerationResult_Injected(nint resultPtr, out MeshGenerationResult ret) { }

	[RequiredByNativeCode]
	private static void InvokeMeshReadyDelegate(nint resultPtr, Action<MeshGenerationResult> onMeshGenerationComplete) { }

}

