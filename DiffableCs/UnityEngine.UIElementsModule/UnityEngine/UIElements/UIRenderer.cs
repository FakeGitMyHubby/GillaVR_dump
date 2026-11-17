namespace UnityEngine.UIElements;

[NativeHeader("Modules/UIElements/Core/Native/Renderer/UIRenderer.h")]
public sealed class UIRenderer : Renderer
{
	internal List<CommandList>[] commandLists; //Field offset: 0x18

	internal void AddDrawCallData(int safeFrameIndex, Material mat, uint textureSlotCount, uint forceRenderType, nint serializedCommandsPtr, int commandCount, CommandListState state) { }

	private static void AddDrawCallData_Injected(nint _unity_self, int safeFrameIndex, nint mat, uint textureSlotCount, uint forceRenderType, nint serializedCommandsPtr, int commandCount, in CommandListState state) { }

	internal void ResetAllDrawCallData() { }

	private static void ResetAllDrawCallData_Injected(nint _unity_self) { }

	internal void ResetDrawCallData(int safeFrameIndex) { }

	private static void ResetDrawCallData_Injected(nint _unity_self, int safeFrameIndex) { }

}

