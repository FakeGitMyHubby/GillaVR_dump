namespace UnityEngine.UIElements.UIR;

internal class CommandListManager : T
{
	private readonly nint m_VertexDecl; //Field offset: 0x10
	private readonly nint m_DefaultStencilState; //Field offset: 0x18
	private uint m_SafeFrameIndex; //Field offset: 0x20
	private Stack<CommandList> m_CommandListPool; //Field offset: 0x28
	private CommandList m_DefaultCommandList; //Field offset: 0x30
	private List<CommandList>[] m_CommandListsArray; //Field offset: 0x38
	private List<CommandList> m_CurrentFrameCommandLists; //Field offset: 0x40
	private List<UIRenderer> m_UIRenderersWithDrawCallData; //Field offset: 0x48
	private List<PanelRenderer> m_PanelRenderersWithDrawCallData; //Field offset: 0x50
	private TextureSlotCount m_TextureSlotCount; //Field offset: 0x58
	private List<SerializedCommand> m_SerializedCommands; //Field offset: 0x60
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x68

	public CommandList defaultCommandList
	{
		 get { } //Length: 8
	}

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public CommandListManager(nint vertexDecl, nint defaultStencilState) { }

	public void AdvanceFrame() { }

	public void BeginSerialize(TextureSlotCount textureSlotCount) { }

	public void Dispose() { }

	protected void Dispose(bool disposing) { }

	public void EndSerialize() { }

	public CommandList get_defaultCommandList() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public CommandList GetOrCreateCommandList(VisualElement owner, Material material, CommandFlags commandFlags) { }

	public void ResetUIRendererDrawCallData() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

