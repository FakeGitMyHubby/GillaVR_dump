namespace System.Security.Cryptography;

[ComVisible(True)]
public abstract class DeriveBytes : T
{

	protected DeriveBytes() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public abstract byte[] GetBytes(int cb) { }

	public abstract void Reset() { }

}

