namespace Mono.Security.Cryptography;

public class ARC4Managed : RC4, T, PlayFabRequestEvent<ConsumePSNEntitlementsRequest>
{
	private byte[] key; //Field offset: 0x48
	private byte[] state; //Field offset: 0x50
	private byte x; //Field offset: 0x58
	private byte y; //Field offset: 0x59
	private bool m_disposed; //Field offset: 0x5A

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

	public override byte[] Key
	{
		 get { } //Length: 148
		 set { } //Length: 252
	}

	public int OutputBlockSize
	{
		 get { } //Length: 8
	}

	public ARC4Managed() { }

	private void CheckInput(byte[] inputBuffer, int inputOffset, int inputCount) { }

	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgvIV) { }

	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgvIV) { }

	protected override void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public override void GenerateIV() { }

	public override void GenerateKey() { }

	public bool get_CanReuseTransform() { }

	public bool get_CanTransformMultipleBlocks() { }

	public int get_InputBlockSize() { }

	public override byte[] get_Key() { }

	public int get_OutputBlockSize() { }

	private int InternalTransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	private void KeySetup(byte[] key) { }

	public override void set_Key(byte[] value) { }

	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

}

