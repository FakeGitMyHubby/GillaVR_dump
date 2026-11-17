namespace UnityEngine.UIElements.UIR;

internal static class CommandManipulator
{

	public static void DisableElementRendering(RenderTreeManager renderTreeManager, VisualElement ve, bool renderingDisabled) { }

	private static void FindHeadCommandInsertionPoint(RenderData renderData, out RenderChainCommand prev, out RenderChainCommand next) { }

	private static RenderChainCommand FindPrevCommand(RenderData candidate, bool searchFromHead) { }

	private static void FindTailCommandInsertionPoint(RenderData renderData, out RenderChainCommand prev, out RenderChainCommand next) { }

	private static void InjectCommandInBetween(RenderChainCommand cmd, bool isHeadCommand, RenderChainCommand prev, RenderChainCommand next) { }

	private static void RemoveChain(RenderTree renderTree, RenderChainCommand first, RenderChainCommand last) { }

	private static void RemoveSingleCommand(RenderTreeManager renderTreeManager, RenderData renderData, RenderChainCommand cmd) { }

	public static void ReplaceHeadCommands(RenderTreeManager renderTreeManager, RenderData renderData, EntryProcessor processor) { }

	public static void ReplaceTailCommands(RenderTreeManager renderTreeManager, RenderData renderData, EntryProcessor processor) { }

	public static void ResetCommands(RenderTreeManager renderTreeManager, RenderData renderData) { }

}

