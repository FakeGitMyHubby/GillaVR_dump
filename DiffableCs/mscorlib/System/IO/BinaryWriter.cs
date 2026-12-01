namespace System.IO;

public class BinaryWriter : IEnumerable<Polygon>
{
	public static readonly BinaryWriter Null; //Field offset: 0x0
	protected Stream OutStream; //Field offset: 0x10
	private byte[] _buffer; //Field offset: 0x18
	private Encoding _encoding; //Field offset: 0x20
	private Encoder _encoder; //Field offset: 0x28
	private bool _leaveOpen; //Field offset: 0x30
	private byte[] _largeByteBuffer; //Field offset: 0x38
	private int _maxChars; //Field offset: 0x40

	public virtual Stream BaseStream
	{
		 get { } //Length: 32
	}

	private static BinaryWriter() { }

	public BinaryWriter(Stream output, Encoding encoding, bool leaveOpen) { }

	protected BinaryWriter() { }

	public BinaryWriter(Stream output) { }

	public BinaryWriter(Stream output, Encoding encoding) { }

	public virtual void Close() { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	public virtual void Flush() { }

	public virtual Stream get_BaseStream() { }

	public virtual void Write(string value) { }

	public virtual void Write(float value) { }

	public virtual void Write(ulong value) { }

	public virtual void Write(long value) { }

	public virtual void Write(uint value) { }

	public virtual void Write(int value) { }

	public virtual void Write(ushort value) { }

	public virtual void Write(char ch) { }

	public virtual void Write(double value) { }

	public virtual void Write(char[] chars) { }

	public virtual void Write(byte[] buffer) { }

	public virtual void Write(sbyte value) { }

	public virtual void Write(byte value) { }

	public virtual void Write(bool value) { }

	public virtual void Write(short value) { }

	public virtual void Write(byte[] buffer, int index, int count) { }

	protected void Write7BitEncodedInt(int value) { }

}

