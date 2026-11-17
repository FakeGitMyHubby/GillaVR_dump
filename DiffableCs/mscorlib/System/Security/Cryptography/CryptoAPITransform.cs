namespace System.Security.Cryptography;

[ComVisible(True)]
public sealed class CryptoAPITransform : T, T
{
	private bool m_disposed; //Field offset: 0x10

	public bool CanReuseTransform
	{
		 get { } //Length: 8
	}

	public bool CanTransformMultipleBlocks
	{
		 get { } //Length: 8
	}

	public int InputBlockSize
	{
		 get { } //Length: 8
	}

	public nint KeyHandle
	{
		 get { } //Length: 8
	}

	public int OutputBlockSize
	{
		 get { } //Length: 8
	}

	internal CryptoAPITransform() { }

	public void Clear() { }

	public void Dispose() { }

	private void Dispose(bool disposing) { }

	public bool get_CanReuseTransform() { }

	public bool get_CanTransformMultipleBlocks() { }

	public int get_InputBlockSize() { }

	public nint get_KeyHandle() { }

	public int get_OutputBlockSize() { }

	[ComVisible(False)]
	public void Reset() { }

	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

}

