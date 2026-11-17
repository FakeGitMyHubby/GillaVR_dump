namespace UnityEngine.Rendering;

[NativeClass("BatchID")]
[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
public struct BatchID : T
{
	public static readonly BatchID Null; //Field offset: 0x0
	public uint value; //Field offset: 0x0

	private static BatchID() { }

	public override bool Equals(object obj) { }

	public bool Equals(BatchID other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(BatchID a, BatchID b) { }

}

