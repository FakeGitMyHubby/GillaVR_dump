namespace System.Security.Cryptography;

[ComVisible(True)]
public abstract class RandomNumberGenerator : T
{

	protected RandomNumberGenerator() { }

	public static RandomNumberGenerator Create() { }

	public static RandomNumberGenerator Create(string rngName) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public static void Fill(Span<byte> data) { }

	internal static void FillSpan(Span<byte> data) { }

	public abstract void GetBytes(byte[] data) { }

	public virtual void GetBytes(byte[] data, int offset, int count) { }

	public virtual void GetBytes(Span<byte> data) { }

	public static int GetInt32(int fromInclusive, int toExclusive) { }

	public static int GetInt32(int toExclusive) { }

	public virtual void GetNonZeroBytes(byte[] data) { }

	public virtual void GetNonZeroBytes(Span<byte> data) { }

}

