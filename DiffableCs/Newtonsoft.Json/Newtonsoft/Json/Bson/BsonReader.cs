namespace Newtonsoft.Json.Bson;

[Obsolete("BSON reading and writing has been moved to its own package. See https://www.nuget.org/packages/Newtonsoft.Json.Bson for more details.")]
public class BsonReader : JsonReader
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public string caseName; //Field offset: 0x10
		[Nullable(0)]
		public Func<UnionCase, bool> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass9_0() { }

		[NullableContext(0)]
		internal bool <ReadJson>b__0(UnionCase c) { }

	}

	private enum BsonReaderState : int
	{
		Normal = null,
		ReferenceStart = null,
		ReferenceRef = null,
		ReferenceId = null,
		CodeWScopeStart = null,
		CodeWScopeCode = null,
		CodeWScopeScope = null,
		CodeWScopeScopeObject = null,
		CodeWScopeScopeEnd = null,
	}

	private const int MaxCharBytesSize = null; //Field offset: 0x0
	private static readonly byte[] SeqRange1; //Field offset: 0x0
	private static readonly byte[] SeqRange2; //Field offset: 0x8
	private static readonly byte[] SeqRange3; //Field offset: 0x10
	private static readonly byte[] SeqRange4; //Field offset: 0x18
	private readonly BinaryReader _reader; //Field offset: 0x78
	private readonly List<ContainerContext> _stack; //Field offset: 0x80
	private byte[] _byteBuffer; //Field offset: 0x88
	private char[] _charBuffer; //Field offset: 0x90
	private BsonType _currentElementType; //Field offset: 0x98
	private BsonReaderState _bsonReaderState; //Field offset: 0x9C
	private ContainerContext _currentContext; //Field offset: 0xA0
	private bool _readRootValueAsArray; //Field offset: 0xA8
	private bool _jsonNet35BinaryCompatibility; //Field offset: 0xA9
	private DateTimeKind _dateTimeKindHandling; //Field offset: 0xAC

	public DateTimeKind DateTimeKindHandling
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[Obsolete("JsonNet35BinaryCompatibility will be removed in a future version of Json.NET.")]
	public bool JsonNet35BinaryCompatibility
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool ReadRootValueAsArray
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static BsonReader() { }

	public BsonReader(BinaryReader reader, bool readRootValueAsArray, DateTimeKind dateTimeKindHandling) { }

	public BsonReader(Stream stream) { }

	public BsonReader(BinaryReader reader) { }

	public BsonReader(Stream stream, bool readRootValueAsArray, DateTimeKind dateTimeKindHandling) { }

	private int BytesInSequence(byte b) { }

	public override void Close() { }

	private void EnsureBuffers() { }

	public DateTimeKind get_DateTimeKindHandling() { }

	public bool get_JsonNet35BinaryCompatibility() { }

	public bool get_ReadRootValueAsArray() { }

	private int GetLastFullCharStop(int start) { }

	private string GetString(int length) { }

	private void MovePosition(int count) { }

	private void PopContext() { }

	private void PushContext(ContainerContext newContext) { }

	public override bool Read() { }

	private byte[] ReadBinary(out BsonBinaryType binaryType) { }

	private byte ReadByte() { }

	private byte[] ReadBytes(int count) { }

	private bool ReadCodeWScope() { }

	private double ReadDouble() { }

	private string ReadElement() { }

	private int ReadInt32() { }

	private long ReadInt64() { }

	private string ReadLengthString() { }

	private bool ReadNormal() { }

	private bool ReadReference() { }

	private string ReadString() { }

	private void ReadType(BsonType type) { }

	private BsonType ReadType() { }

	public void set_DateTimeKindHandling(DateTimeKind value) { }

	public void set_JsonNet35BinaryCompatibility(bool value) { }

	public void set_ReadRootValueAsArray(bool value) { }

}

