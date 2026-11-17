namespace UnityEngine.UIElements.UIR;

internal class TextureSlotManager
{
	internal static readonly int k_MaxSlotCount; //Field offset: 0x0
	internal static readonly int k_SlotSize; //Field offset: 0x4
	internal static int[] slotIds; //Field offset: 0x8
	internal static readonly int textureTableId; //Field offset: 0x10
	private TextureId[] m_Textures; //Field offset: 0x10
	private int[] m_LastUseTime; //Field offset: 0x18
	private int m_CurrentTime; //Field offset: 0x20
	private int m_BatchTime; //Field offset: 0x24
	private Vector4[] m_GpuTextures; //Field offset: 0x28
	private int m_SlotCount; //Field offset: 0x30
	[CompilerGenerated]
	private int <FreeSlots>k__BackingField; //Field offset: 0x34
	internal TextureRegistry textureRegistry; //Field offset: 0x38

	public int FreeSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static TextureSlotManager() { }

	public TextureSlotManager() { }

	public void Bind(TextureId id, float sdfScale, float sharpness, bool isPremultiplied, int slot, MaterialPropertyBlock mat, CommandList commandList = null) { }

	public int FindOldestSlot() { }

	[CompilerGenerated]
	public int get_FreeSlots() { }

	public int IndexOf(TextureId id) { }

	public void MarkUsed(int slotIndex) { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_FreeSlots(int value) { }

	public void SetGpuData(int slotIndex, TextureId id, int textureWidth, int textureHeight, float sdfScale, float sharpness, bool isPremultiplied) { }

	public void StartNewBatch(int slotCount) { }

	private void Unbind(int first, int count = null) { }

}

