namespace UnityEngine.XR;

public class XRMeshSubsystem
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(XRInputSubsystem xrInputSubsystem) { }

	}


	public XRMeshSubsystem() { }

	private static MeshGenerationResult GetMeshGenerationResult(nint resultPtr) { }

	private static void GetMeshGenerationResult_Injected(nint resultPtr, out MeshGenerationResult ret) { }

	private static void InvokeMeshReadyDelegate(nint resultPtr, Action<MeshGenerationResult> onMeshGenerationComplete) { }

}

