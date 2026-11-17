namespace UnityEngine.UIElements.UIR;

internal class BestFitAllocator
{
	[CompilerGenerated]
	private static class <>O
	{
		public static Func<Block> <0>__CreateBlock; //Field offset: 0x0
		public static Action<Block> <1>__ResetBlock; //Field offset: 0x8

	}

	private class BlockPool
	{
		internal struct DrawStatistics
		{
			public int currentFrameIndex; //Field offset: 0x0
			public uint totalIndices; //Field offset: 0x4
			public uint commandCount; //Field offset: 0x8
			public uint skippedCommandCount; //Field offset: 0xC
			public uint drawCommandCount; //Field offset: 0x10
			public uint disableCommandCount; //Field offset: 0x14
			public uint materialSetCount; //Field offset: 0x18
			public uint drawRangeCount; //Field offset: 0x1C
			public uint drawRangeCallCount; //Field offset: 0x20
			public uint immediateDraws; //Field offset: 0x24
			public uint stencilRefChanges; //Field offset: 0x28

		}


		public BlockPool() { }

		private static Block CreateBlock() { }

		private static void ResetBlock(Block block) { }

	}

	[CompilerGenerated]
	private readonly uint <totalSize>k__BackingField; //Field offset: 0x10
	private Block m_FirstBlock; //Field offset: 0x18
	private Block m_FirstAvailableBlock; //Field offset: 0x20
	private BlockPool m_BlockPool; //Field offset: 0x28
	private uint m_HighWatermark; //Field offset: 0x30

	public uint highWatermark
	{
		 get { } //Length: 8
	}

	public uint totalSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BestFitAllocator(uint size) { }

	public Alloc Allocate(uint size) { }

	private Block BestFitFindAvailableBlock(uint size) { }

	private Block CoalesceBlockWithPrevious(Block block) { }

	public void Free(Alloc alloc) { }

	public uint get_highWatermark() { }

	[CompilerGenerated]
	public uint get_totalSize() { }

	private void SplitBlock(Block block, uint size) { }

}

