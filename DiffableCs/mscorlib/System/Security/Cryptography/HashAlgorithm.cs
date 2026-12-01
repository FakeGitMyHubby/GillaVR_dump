namespace System.Security.Cryptography;

public abstract class HashAlgorithm : T, IConstructor<Translate>
{
	private bool _disposed; //Field offset: 0x10
	protected int HashSizeValue; //Field offset: 0x14
	protected internal byte[] HashValue; //Field offset: 0x18
	protected int State; //Field offset: 0x20

	public virtual bool CanReuseTransform
	{
		 get { } //Length: 8
	}

	public virtual bool CanTransformMultipleBlocks
	{
		 get { } //Length: 8
	}

	public virtual byte[] Hash
	{
		 get { } //Length: 236
	}

	public virtual int HashSize
	{
		 get { } //Length: 8
	}

	public virtual int InputBlockSize
	{
		 get { } //Length: 8
	}

	public virtual int OutputBlockSize
	{
		 get { } //Length: 8
	}

	protected HashAlgorithm() { }

	private byte[] CaptureHashCodeAndReinitialize() { }

	public void Clear() { }

	public byte[] ComputeHash(byte[] buffer) { }

	public byte[] ComputeHash(byte[] buffer, int offset, int count) { }

	public byte[] ComputeHash(Stream inputStream) { }

	public static HashAlgorithm Create() { }

	public static HashAlgorithm Create(string hashName) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual bool get_CanReuseTransform() { }

	public virtual bool get_CanTransformMultipleBlocks() { }

	public virtual byte[] get_Hash() { }

	public virtual int get_HashSize() { }

	public virtual int get_InputBlockSize() { }

	public virtual int get_OutputBlockSize() { }

	protected virtual void HashCore(ReadOnlySpan<byte> source) { }

	protected abstract void HashCore(byte[] array, int ibStart, int cbSize) { }

	protected abstract byte[] HashFinal() { }

	public abstract void Initialize() { }

	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	public bool TryComputeHash(ReadOnlySpan<byte> source, Span<byte> destination, out int bytesWritten) { }

	protected virtual bool TryHashFinal(Span<byte> destination, out int bytesWritten) { }

	private void ValidateTransformBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

}

