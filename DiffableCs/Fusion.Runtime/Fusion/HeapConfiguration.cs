namespace Fusion;

public class HeapConfiguration : T
{
	internal const int PageCountMin = null; //Field offset: 0x0
	internal const int PageCountMax = null; //Field offset: 0x0
	public PageSizes PageShift; //Field offset: 0x10
	public int PageCount; //Field offset: 0x14
	public int GlobalsSize; //Field offset: 0x18

	public HeapConfiguration() { }

	public HeapConfiguration Init(int globalsSize) { }

	public void SanityCheck() { }

	internal Config ToAllocatorConfig() { }

	public override string ToString() { }

}

