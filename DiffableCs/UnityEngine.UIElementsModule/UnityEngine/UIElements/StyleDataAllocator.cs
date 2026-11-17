namespace UnityEngine.UIElements;

[NativeHeader("Modules/UIElements/Core/Native/Unmanaged/StyleDataAllocator.bindings.h")]
internal static class StyleDataAllocator
{

	internal static nint Allocate(StyleDataType type) { }

	internal static void Free(nint ptr, StyleDataType type) { }

	internal static StyleDataType GetType() { }

}

