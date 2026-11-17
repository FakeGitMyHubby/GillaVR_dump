namespace UnityEngine.Rendering;

[NativeClass("BatchMaterialID")]
[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
public struct BatchMaterialID : AlignOfHelper<UnsafeList<Info>>
{
	public static readonly BatchMaterialID Null; //Field offset: 0x0
	public uint value; //Field offset: 0x0

	private static BatchMaterialID() { }

	public override bool Equals(object obj) { }

	public bool Equals(BatchMaterialID other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(BatchMaterialID a, BatchMaterialID b) { }

}

