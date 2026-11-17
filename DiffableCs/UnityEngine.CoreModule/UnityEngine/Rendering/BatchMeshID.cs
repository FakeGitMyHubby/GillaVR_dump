namespace UnityEngine.Rendering;

[NativeClass("BatchMeshID")]
[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
public struct BatchMeshID : T
{
	public static readonly BatchMeshID Null; //Field offset: 0x0
	public uint value; //Field offset: 0x0

	private static BatchMeshID() { }

	public override bool Equals(object obj) { }

	public bool Equals(BatchMeshID other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(BatchMeshID a, BatchMeshID b) { }

}

