namespace System.Security.Cryptography;

[ComVisible(True)]
public class MACTripleDES : KeyedHashAlgorithm
{
	private const int m_bitsPerByte = null; //Field offset: 0x0
	private ICryptoTransform m_encryptor; //Field offset: 0x30
	private CryptoStream _cs; //Field offset: 0x38
	private TailStream _ts; //Field offset: 0x40
	private int m_bytesPerBlock; //Field offset: 0x48
	private TripleDES des; //Field offset: 0x50

	[ComVisible(False)]
	public PaddingMode Padding
	{
		 get { } //Length: 32
		 set { } //Length: 132
	}

	public MACTripleDES() { }

	public MACTripleDES(byte[] rgbKey) { }

	public MACTripleDES(string strTripleDES, byte[] rgbKey) { }

	protected override void Dispose(bool disposing) { }

	public PaddingMode get_Padding() { }

	protected override void HashCore(byte[] rgbData, int ibStart, int cbSize) { }

	protected override byte[] HashFinal() { }

	public override void Initialize() { }

	public void set_Padding(PaddingMode value) { }

}

