namespace System.Security.Cryptography;

[ComVisible(True)]
public abstract class SymmetricAlgorithm : T
{
	protected int BlockSizeValue; //Field offset: 0x10
	protected int FeedbackSizeValue; //Field offset: 0x14
	protected byte[] IVValue; //Field offset: 0x18
	protected byte[] KeyValue; //Field offset: 0x20
	protected KeySizes[] LegalBlockSizesValue; //Field offset: 0x28
	protected KeySizes[] LegalKeySizesValue; //Field offset: 0x30
	protected int KeySizeValue; //Field offset: 0x38
	protected CipherMode ModeValue; //Field offset: 0x3C
	protected PaddingMode PaddingValue; //Field offset: 0x40

	public virtual int BlockSize
	{
		 get { } //Length: 8
		 set { } //Length: 256
	}

	public virtual int FeedbackSize
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public virtual byte[] IV
	{
		 get { } //Length: 148
		 set { } //Length: 352
	}

	public virtual byte[] Key
	{
		 get { } //Length: 148
		 set { } //Length: 380
	}

	public virtual int KeySize
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	public virtual KeySizes[] LegalBlockSizes
	{
		 get { } //Length: 120
	}

	public virtual KeySizes[] LegalKeySizes
	{
		 get { } //Length: 120
	}

	public virtual CipherMode Mode
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	public virtual PaddingMode Padding
	{
		 get { } //Length: 8
		 set { } //Length: 108
	}

	protected SymmetricAlgorithm() { }

	public void Clear() { }

	public static SymmetricAlgorithm Create(string algName) { }

	public static SymmetricAlgorithm Create() { }

	public abstract ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV) { }

	public virtual ICryptoTransform CreateDecryptor() { }

	public abstract ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV) { }

	public virtual ICryptoTransform CreateEncryptor() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public abstract void GenerateIV() { }

	public abstract void GenerateKey() { }

	public virtual int get_BlockSize() { }

	public virtual int get_FeedbackSize() { }

	public virtual byte[] get_IV() { }

	public virtual byte[] get_Key() { }

	public virtual int get_KeySize() { }

	public virtual KeySizes[] get_LegalBlockSizes() { }

	public virtual KeySizes[] get_LegalKeySizes() { }

	public virtual CipherMode get_Mode() { }

	public virtual PaddingMode get_Padding() { }

	public virtual void set_BlockSize(int value) { }

	public virtual void set_FeedbackSize(int value) { }

	public virtual void set_IV(byte[] value) { }

	public virtual void set_Key(byte[] value) { }

	public virtual void set_KeySize(int value) { }

	public virtual void set_Mode(CipherMode value) { }

	public virtual void set_Padding(PaddingMode value) { }

	public bool ValidKeySize(int bitLength) { }

}

