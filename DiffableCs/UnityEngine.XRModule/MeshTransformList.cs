//Type is in global namespace

[IsReadOnly]
[NativeConditional("ENABLE_XR")]
private struct MeshTransformList : T
{
	private readonly nint m_Self; //Field offset: 0x0

	public void Dispose() { }

	[FreeFunction("UnityXRMeshTransformList_Dispose")]
	private static void Dispose(nint self) { }

}

