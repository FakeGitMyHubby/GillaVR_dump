namespace Fusion;

[IsReadOnly]
public struct FusionUnsafeAllocInfo
{
	public readonly string FilePath; //Field offset: 0x0
	public readonly int LineNumber; //Field offset: 0x8
	public readonly int Size; //Field offset: 0xC
	public readonly int Align; //Field offset: 0x10
	public readonly string StackTrace; //Field offset: 0x18
	[NativeInteger]
	public readonly nint Ptr; //Field offset: 0x20

	public FusionUnsafeAllocInfo(nint ptr, int size, int align, string filePath, int lineNumber, string stackTrace) { }

}

