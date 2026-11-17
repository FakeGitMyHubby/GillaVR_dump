namespace UnityEngine.VFX;

[NativeHeader("Modules/VFX/Public/VFXSpawnerState.h")]
[RequiredByNativeCode]
public sealed class VFXSpawnerState : T
{
	private nint m_Ptr; //Field offset: 0x10
	private bool m_Owner; //Field offset: 0x18
	private VFXEventAttribute m_WrapEventAttribute; //Field offset: 0x20

	internal VFXSpawnerState(nint ptr, bool owner) { }

	[RequiredByNativeCode]
	internal static VFXSpawnerState CreateSpawnerStateWrapper() { }

	public void Dispose() { }

	protected override void Finalize() { }

	[NativeMethod(IsThreadSafe = True)]
	private static void Internal_Destroy(nint ptr) { }

	private void PrepareWrapper() { }

	private void Release() { }

	[RequiredByNativeCode]
	internal void SetWrapValue(nint ptrToSpawnerState, nint ptrToEventAttribute) { }

}

