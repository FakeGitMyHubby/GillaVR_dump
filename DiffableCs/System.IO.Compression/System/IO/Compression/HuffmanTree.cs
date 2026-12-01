namespace System.IO.Compression;

internal sealed class HuffmanTree
{
	private static readonly HuffmanTree <StaticLiteralLengthTree>k__BackingField; //Field offset: 0x0
	private static readonly HuffmanTree <StaticDistanceTree>k__BackingField; //Field offset: 0x8
	private readonly int _tableBits; //Field offset: 0x10
	private readonly short[] _table; //Field offset: 0x18
	private readonly short[] _left; //Field offset: 0x20
	private readonly short[] _right; //Field offset: 0x28
	private readonly byte[] _codeLengthArray; //Field offset: 0x30
	private readonly int _tableMask; //Field offset: 0x38

	public static HuffmanTree StaticDistanceTree
	{
		 get { } //Length: 88
	}

	public static HuffmanTree StaticLiteralLengthTree
	{
		 get { } //Length: 88
	}

	private static HuffmanTree() { }

	public HuffmanTree(byte[] codeLengths) { }

	private uint[] CalculateHuffmanCode() { }

	private void CreateTable() { }

	public static HuffmanTree get_StaticDistanceTree() { }

	public static HuffmanTree get_StaticLiteralLengthTree() { }

	public int GetNextSymbol(InputBuffer input) { }

	private static byte[] GetStaticDistanceTreeLength() { }

	private static byte[] GetStaticLiteralTreeLength() { }

}

