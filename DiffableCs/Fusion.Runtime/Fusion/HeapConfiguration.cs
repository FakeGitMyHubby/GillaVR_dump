namespace Fusion;

public class HeapConfiguration : Action<Reply>
{
	internal const int PageCountMin = null; //Field offset: 0x0
	internal const int PageCountMax = null; //Field offset: 0x0
	[InlineHelp]
	public PageSizes PageShift; //Field offset: 0x10
	[InlineHelp]
	[Range(16, 4096)]
	public int PageCount; //Field offset: 0x14
	[HideInInspector]
	[InlineHelp]
	public int GlobalsSize; //Field offset: 0x18

	public HeapConfiguration() { }

	public HeapConfiguration Init(int globalsSize) { }

	public void SanityCheck() { }

	internal Config ToAllocatorConfig() { }

	public override string ToString() { }

}

