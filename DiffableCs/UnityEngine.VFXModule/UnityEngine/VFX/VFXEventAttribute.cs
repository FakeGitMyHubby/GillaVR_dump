namespace UnityEngine.VFX;

[NativeHeader("Modules/VFX/Public/VFXEventAttribute.h")]
[RequiredByNativeCode]
public sealed class VFXEventAttribute : IEquatable<InheritedData>
{
	private nint m_Ptr; //Field offset: 0x10
	private bool m_Owner; //Field offset: 0x18
	private VisualEffectAsset m_VfxAsset; //Field offset: 0x20

	private VFXEventAttribute(nint ptr, bool owner, VisualEffectAsset vfxAsset) { }

	internal static VFXEventAttribute CreateEventAttributeWrapper() { }

	public void Dispose() { }

	protected override void Finalize() { }

	internal static nint Internal_Create() { }

	[NativeMethod(IsThreadSafe = True)]
	internal static void Internal_Destroy(nint ptr) { }

	internal void Internal_InitFromAsset(VisualEffectAsset vfxAsset) { }

	private static void Internal_InitFromAsset_Injected(nint _unity_self, nint vfxAsset) { }

	internal static VFXEventAttribute Internal_InstanciateVFXEventAttribute(VisualEffectAsset vfxAsset) { }

	private void Release() { }

	internal void SetWrapValue(nint ptrToEventAttribute) { }

}

