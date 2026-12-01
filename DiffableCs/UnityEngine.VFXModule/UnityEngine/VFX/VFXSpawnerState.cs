namespace UnityEngine.VFX;

public sealed class VFXSpawnerState : PlayFabRequestEvent<RefreshPSNAuthTokenRequest>
{
	private nint m_Ptr; //Field offset: 0x10
	private bool m_Owner; //Field offset: 0x18
	private VFXEventAttribute m_WrapEventAttribute; //Field offset: 0x20

	internal VFXSpawnerState(nint ptr, bool owner) { }

	internal static VFXSpawnerState CreateSpawnerStateWrapper() { }

	public void Dispose() { }

	protected override void Finalize() { }

	private static void Internal_Destroy(nint ptr) { }

	private void PrepareWrapper() { }

	private void Release() { }

	internal void SetWrapValue(nint ptrToSpawnerState, nint ptrToEventAttribute) { }

}

