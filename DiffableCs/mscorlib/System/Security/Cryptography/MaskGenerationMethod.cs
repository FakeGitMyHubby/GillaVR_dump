namespace System.Security.Cryptography;

[ComVisible(True)]
public abstract class MaskGenerationMethod
{

	protected MaskGenerationMethod() { }

	[ComVisible(True)]
	public abstract byte[] GenerateMask(byte[] rgbSeed, int cbReturn) { }

}

