namespace System.Xml;

public class UniqueId
{
	private static short[] char2val; //Field offset: 0x0
	private long idLow; //Field offset: 0x10
	private long idHigh; //Field offset: 0x18
	private string s; //Field offset: 0x20

	public int CharArrayLength
	{
		 get { } //Length: 24
	}

	public bool IsGuid
	{
		 get { } //Length: 20
	}

	private static UniqueId() { }

	public UniqueId(byte[] guid, int offset) { }

	public UniqueId(string value) { }

	public override bool Equals(object obj) { }

	public int get_CharArrayLength() { }

	public bool get_IsGuid() { }

	public override int GetHashCode() { }

	public static bool op_Equality(UniqueId id1, UniqueId id2) { }

	public int ToCharArray(char[] chars, int offset) { }

	public override string ToString() { }

	public bool TryGetGuid(byte[] buffer, int offset) { }

	private int UnsafeDecode(short* char2val, char ch1, char ch2) { }

	private void UnsafeEncode(char* val2char, byte b, char* pch) { }

	private int UnsafeGetInt32(byte* pb) { }

	private long UnsafeGetInt64(byte* pb) { }

	private void UnsafeParse(char* chars, int charCount) { }

	private void UnsafeSetInt32(int value, byte* pb) { }

	private void UnsafeSetInt64(long value, byte* pb) { }

}

