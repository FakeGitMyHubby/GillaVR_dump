namespace UnityEngine.UIElements.UIR;

internal static class RenderEvents
{
	private static readonly ProfilerMarker k_NudgeVerticesMarker; //Field offset: 0x0
	private static readonly float VisibilityTreshold; //Field offset: 0x8

	private static RenderEvents() { }

	internal static uint DepthFirstOnChildAdded(RenderTreeManager renderTreeManager, VisualElement parent, VisualElement ve, int index) { }

	private static void DepthFirstOnClippingChanged(RenderTreeManager renderTreeManager, RenderData parentRenderData, RenderData renderData, uint dirtyID, bool hierarchical, bool isRootOfChange, bool isPendingHierarchicalRepaint, bool inheritedClipRectIDChanged, bool inheritedMaskingChanged, UIRenderDevice device, ref ChainBuilderStats stats) { }

	internal static uint DepthFirstOnElementRemoving(RenderTreeManager renderTreeManager, VisualElement ve) { }

	private static void DepthFirstOnOpacityChanged(RenderTreeManager renderTreeManager, float parentCompositeOpacity, RenderData renderData, uint dirtyID, bool hierarchical, ref ChainBuilderStats stats, bool isDoingFullVertexRegeneration = null) { }

	private static void DepthFirstOnTransformOrSizeChanged(RenderTreeManager renderTreeManager, RenderData renderData, uint dirtyID, UIRenderDevice device, bool isAncestorOfChangeSkinned, bool transformChanged, ref ChainBuilderStats stats) { }

	private static void DepthFirstRemoveRenderData(RenderTreeManager renderTreeManager, RenderData renderData) { }

	private static ClipMethod DetermineSelfClipMethod(RenderTreeManager renderTreeManager, RenderData renderData) { }

	private static void DisconnectRenderTreeFromParent(RenderTree parentTree, RenderTree nestedTree) { }

	private static void DisconnectSubTree(RenderData renderData) { }

	private static void DoDepthFirstRemoveRenderData(RenderTreeManager renderTreeManager, RenderData renderData) { }

	private static Vector4 GetClipRectIDClipInfo(RenderData renderData) { }

	private static Matrix4x4 GetTransformIDTransformInfo(RenderData renderData) { }

	private static bool InitColorIDs(RenderTreeManager renderTreeManager, VisualElement ve) { }

	internal static bool NeedsColorID(VisualElement ve) { }

	internal static bool NeedsTextCoreSettings(TextElement te) { }

	private static bool NeedsTransformID(VisualElement ve) { }

	private static bool NudgeVerticesToNewSpace(RenderData renderData, RenderTreeManager renderTreeManager, UIRenderDevice device) { }

	private static void OnColorChanged(RenderTreeManager renderTreeManager, RenderData renderData, uint dirtyID, ref ChainBuilderStats stats) { }

	private static void PrepareNudgeVertices(UIRenderDevice device, MeshHandle mesh, out nint src, out nint dst, out int count) { }

	internal static void ProcessOnClippingChanged(RenderTreeManager renderTreeManager, RenderData renderData, uint dirtyID, ref ChainBuilderStats stats) { }

	internal static void ProcessOnColorChanged(RenderTreeManager renderTreeManager, RenderData renderData, uint dirtyID, ref ChainBuilderStats stats) { }

	internal static void ProcessOnOpacityChanged(RenderTreeManager renderTreeManager, RenderData renderData, uint dirtyID, ref ChainBuilderStats stats) { }

	internal static void ProcessOnTransformOrSizeChanged(RenderTreeManager renderTreeManager, RenderData renderData, uint dirtyID, ref ChainBuilderStats stats) { }

	private static void ResetRenderData(RenderTreeManager renderTreeManager, RenderData renderData) { }

	public static void SetColorValues(RenderTreeManager renderTreeManager, VisualElement ve) { }

	private static bool UpdateLocalFlipsWinding(RenderData renderData) { }

	public static bool UpdateTextCoreSettings(RenderTreeManager renderTreeManager, TextElement te) { }

	private static void UpdateZeroScaling(RenderData renderData) { }

}

