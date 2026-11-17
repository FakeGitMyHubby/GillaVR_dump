namespace UnityEngine;

[NativeHeader("Runtime/Export/Bootstrap/BootConfig.bindings.h")]
internal class BootConfigData
{
	private nint m_Ptr; //Field offset: 0x10

	private BootConfigData(nint nativeHandle) { }

	[RequiredByNativeCode]
	private static BootConfigData WrapBootConfigData(nint nativeHandle) { }

}

