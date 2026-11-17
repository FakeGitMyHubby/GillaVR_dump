namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUIState.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal class ObjectGUIState : IEnumerator<Substring>
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(GUIStyle guiStyle) { }

	}

	internal nint m_Ptr; //Field offset: 0x10

	public ObjectGUIState() { }

	private void Destroy() { }

	public void Dispose() { }

	protected override void Finalize() { }

	private static nint Internal_Create() { }

	[NativeMethod(IsThreadSafe = True)]
	private static void Internal_Destroy(nint ptr) { }

}

