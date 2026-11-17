namespace UnityEngine.UIElements.UIR;

internal class DefaultElementBuilder : BaseElementBuilder
{
	private RenderTreeManager m_RenderTreeManager; //Field offset: 0x10

	public DefaultElementBuilder(RenderTreeManager renderTreeManager) { }

	protected override void DrawVisualElementBackground(MeshGenerationContext mgc) { }

	protected override void DrawVisualElementBorder(MeshGenerationContext mgc) { }

	protected override void DrawVisualElementStencilMask(MeshGenerationContext mgc) { }

	private static void GenerateStencilClipEntryForRoundedRectBackground(MeshGenerationContext mgc) { }

	public override bool RequiresStencilMask(VisualElement ve) { }

	public override void ScheduleMeshGenerationJobs(MeshGenerationContext mgc) { }

}

