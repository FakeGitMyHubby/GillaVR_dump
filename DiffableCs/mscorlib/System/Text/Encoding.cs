namespace System.Text;

[ComVisible(True)]
public abstract class Encoding : T
{
	private sealed class Decoder : DecoderNLS
	{
		internal int lastByte; //Field offset: 0x30
		internal char lastChar; //Field offset: 0x34

		internal override bool HasState
		{
			 get { } //Length: 36
		}

		public Decoder(UnicodeEncoding encoding) { }

		internal override bool get_HasState() { }

		public override void Reset() { }

	}

	internal class DefaultDecoder : Decoder, T, T
	{
		private Encoding m_encoding; //Field offset: 0x20
		private bool m_hasInitializedEncoding; //Field offset: 0x28

		public DefaultDecoder(Encoding encoding) { }

		internal DefaultDecoder(SerializationInfo info, StreamingContext context) { }

		public override int GetCharCount(byte[] bytes, int index, int count) { }

		public override int GetCharCount(byte[] bytes, int index, int count, bool flush) { }

		public override int GetCharCount(byte* bytes, int count, bool flush) { }

		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush) { }

		public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush) { }

		public object GetRealObject(StreamingContext context) { }

		private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	}

	internal class DefaultEncoder : Encoder, T, T
	{
		private Encoding m_encoding; //Field offset: 0x20
		private bool m_hasInitializedEncoding; //Field offset: 0x28
		internal char charLeftOver; //Field offset: 0x2A

		public DefaultEncoder(Encoding encoding) { }

		internal DefaultEncoder(SerializationInfo info, StreamingContext context) { }

		public override int GetByteCount(char[] chars, int index, int count, bool flush) { }

		public override int GetByteCount(char* chars, int count, bool flush) { }

		public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush) { }

		public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush) { }

		public object GetRealObject(StreamingContext context) { }

		private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	}

	internal class EncodingCharBuffer
	{
		private char* chars; //Field offset: 0x10
		private char* charStart; //Field offset: 0x18
		private char* charEnd; //Field offset: 0x20
		private int charCountResult; //Field offset: 0x28
		private Encoding enc; //Field offset: 0x30
		private DecoderNLS decoder; //Field offset: 0x38
		private byte* byteStart; //Field offset: 0x40
		private byte* byteEnd; //Field offset: 0x48
		private byte* bytes; //Field offset: 0x50
		private DecoderFallbackBuffer fallbackBuffer; //Field offset: 0x58

		internal int BytesUsed
		{
			 get { } //Length: 16
		}

		internal int Count
		{
			 get { } //Length: 8
		}

		internal bool MoreData
		{
			 get { } //Length: 16
		}

		internal EncodingCharBuffer(Encoding enc, DecoderNLS decoder, char* charStart, int charCount, byte* byteStart, int byteCount) { }

		internal bool AddChar(char ch, int numBytes) { }

		internal bool AddChar(char ch) { }

		internal void AdjustBytes(int count) { }

		internal bool Fallback(byte fallbackByte) { }

		internal bool Fallback(byte[] byteBuffer) { }

		internal int get_BytesUsed() { }

		internal int get_Count() { }

		internal bool get_MoreData() { }

		internal byte GetNextByte() { }

	}

	private static Encoding defaultEncoding; //Field offset: 0x0
	private static Encoding unicodeEncoding; //Field offset: 0x8
	private static Encoding bigEndianUnicode; //Field offset: 0x10
	private static Encoding utf7Encoding; //Field offset: 0x18
	private static Encoding utf8Encoding; //Field offset: 0x20
	private static Encoding utf32Encoding; //Field offset: 0x28
	private static Encoding asciiEncoding; //Field offset: 0x30
	private static Encoding latin1Encoding; //Field offset: 0x38
	private static Dictionary<int, Encoding> encodings; //Field offset: 0x40
	private static object s_InternalSyncObject; //Field offset: 0x48
	internal int m_codePage; //Field offset: 0x10
	internal CodePageDataItem dataItem; //Field offset: 0x18
	internal bool m_deserializedFromEverett; //Field offset: 0x20
	[OptionalField(VersionAdded = 2)]
	private bool m_isReadOnly; //Field offset: 0x21
	[OptionalField(VersionAdded = 2)]
	internal EncoderFallback encoderFallback; //Field offset: 0x28
	[OptionalField(VersionAdded = 2)]
	internal DecoderFallback decoderFallback; //Field offset: 0x30

	public static Encoding ASCII
	{
		 get { } //Length: 164
	}

	public static Encoding BigEndianUnicode
	{
		 get { } //Length: 212
	}

	public virtual int CodePage
	{
		 get { } //Length: 8
	}

	[ComVisible(False)]
	public DecoderFallback DecoderFallback
	{
		 get { } //Length: 8
		 set { } //Length: 188
	}

	public static Encoding Default
	{
		 get { } //Length: 140
	}

	[ComVisible(False)]
	public EncoderFallback EncoderFallback
	{
		 get { } //Length: 8
		 set { } //Length: 188
	}

	public virtual string EncodingName
	{
		 get { } //Length: 12
	}

	private static object InternalSyncObject
	{
		 get { } //Length: 152
	}

	[ComVisible(False)]
	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	private static Encoding Latin1
	{
		 get { } //Length: 164
	}

	public virtual ReadOnlySpan<byte> Preamble
	{
		 get { } //Length: 84
	}

	public static Encoding Unicode
	{
		 get { } //Length: 208
	}

	public static Encoding UTF32
	{
		 get { } //Length: 172
	}

	public static Encoding UTF7
	{
		 get { } //Length: 164
	}

	public static Encoding UTF8
	{
		 get { } //Length: 168
	}

	public virtual string WebName
	{
		 get { } //Length: 48
	}

	protected Encoding() { }

	protected Encoding(int codePage) { }

	[ComVisible(False)]
	public virtual object Clone() { }

	private static Encoding CreateDefaultEncoding() { }

	internal void DeserializeEncoding(SerializationInfo info, StreamingContext context) { }

	public override bool Equals(object value) { }

	public static Encoding get_ASCII() { }

	public static Encoding get_BigEndianUnicode() { }

	public virtual int get_CodePage() { }

	public DecoderFallback get_DecoderFallback() { }

	public static Encoding get_Default() { }

	public EncoderFallback get_EncoderFallback() { }

	public virtual string get_EncodingName() { }

	private static object get_InternalSyncObject() { }

	public bool get_IsReadOnly() { }

	private static Encoding get_Latin1() { }

	public virtual ReadOnlySpan<byte> get_Preamble() { }

	public static Encoding get_Unicode() { }

	public static Encoding get_UTF32() { }

	public static Encoding get_UTF7() { }

	public static Encoding get_UTF8() { }

	public virtual string get_WebName() { }

	internal virtual char[] GetBestFitBytesToUnicodeData() { }

	internal virtual char[] GetBestFitUnicodeToBytesData() { }

	public virtual int GetByteCount(ReadOnlySpan<char> chars) { }

	public virtual int GetByteCount(string s) { }

	public abstract int GetByteCount(char[] chars, int index, int count) { }

	[CLSCompliant(False)]
	[ComVisible(False)]
	public virtual int GetByteCount(char* chars, int count) { }

	internal virtual int GetByteCount(char* chars, int count, EncoderNLS encoder) { }

	[CLSCompliant(False)]
	[ComVisible(False)]
	public virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	public virtual int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	public virtual byte[] GetBytes(string s) { }

	public abstract int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	internal virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	public virtual byte[] GetBytes(char[] chars) { }

	public virtual byte[] GetBytes(char[] chars, int index, int count) { }

	public virtual int GetBytes(ReadOnlySpan<char> chars, Span<byte> bytes) { }

	public virtual int GetCharCount(ReadOnlySpan<byte> bytes) { }

	public abstract int GetCharCount(byte[] bytes, int index, int count) { }

	[CLSCompliant(False)]
	[ComVisible(False)]
	public virtual int GetCharCount(byte* bytes, int count) { }

	internal virtual int GetCharCount(byte* bytes, int count, DecoderNLS decoder) { }

	public virtual char[] GetChars(byte[] bytes, int index, int count) { }

	public abstract int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	[CLSCompliant(False)]
	[ComVisible(False)]
	public virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	internal virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS decoder) { }

	public virtual int GetChars(ReadOnlySpan<byte> bytes, Span<char> chars) { }

	private void GetDataItem() { }

	public virtual Decoder GetDecoder() { }

	public virtual Encoder GetEncoder() { }

	public static Encoding GetEncoding(string name, EncoderFallback encoderFallback, DecoderFallback decoderFallback) { }

	public static Encoding GetEncoding(string name) { }

	public static Encoding GetEncoding(int codepage) { }

	public static Encoding GetEncoding(int codepage, EncoderFallback encoderFallback, DecoderFallback decoderFallback) { }

	public override int GetHashCode() { }

	public abstract int GetMaxByteCount(int charCount) { }

	public abstract int GetMaxCharCount(int byteCount) { }

	public virtual byte[] GetPreamble() { }

	public virtual string GetString(byte[] bytes) { }

	public virtual string GetString(byte[] bytes, int index, int count) { }

	public string GetString(ReadOnlySpan<byte> bytes) { }

	[CLSCompliant(False)]
	[ComVisible(False)]
	public string GetString(byte* bytes, int byteCount) { }

	internal void OnDeserialized() { }

	[OnDeserialized]
	private void OnDeserialized(StreamingContext ctx) { }

	internal void OnDeserializing() { }

	[OnDeserializing]
	private void OnDeserializing(StreamingContext ctx) { }

	[OnSerializing]
	private void OnSerializing(StreamingContext ctx) { }

	internal void SerializeEncoding(SerializationInfo info, StreamingContext context) { }

	public void set_DecoderFallback(DecoderFallback value) { }

	public void set_EncoderFallback(EncoderFallback value) { }

	internal virtual void SetDefaultFallbacks() { }

	internal void setReadOnly(bool value = null) { }

	internal void ThrowBytesOverflow() { }

	internal void ThrowBytesOverflow(EncoderNLS encoder, bool nothingEncoded) { }

	internal void ThrowCharsOverflow() { }

	internal void ThrowCharsOverflow(DecoderNLS decoder, bool nothingDecoded) { }

}

