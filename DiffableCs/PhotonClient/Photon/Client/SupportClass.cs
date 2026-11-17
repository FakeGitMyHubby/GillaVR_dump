namespace Photon.Client;

public class SupportClass
{
	private class ReceiveContext
	{
		public Socket workSocket; //Field offset: 0x10
		public int ReceivedHeaderBytes; //Field offset: 0x18
		public byte[] HeaderBuffer; //Field offset: 0x20
		public int ExpectedMessageBytes; //Field offset: 0x28
		public int ReceivedMessageBytes; //Field offset: 0x2C
		public byte[] MessageBuffer; //Field offset: 0x30

		public byte[] CurrentBuffer
		{
			 get { } //Length: 28
		}

		public int CurrentExpected
		{
			 get { } //Length: 20
		}

		public int CurrentOffset
		{
			 get { } //Length: 28
		}

		public bool ReadingHeader
		{
			 get { } //Length: 16
		}

		public bool ReadingMessage
		{
			 get { } //Length: 16
		}

		public ReceiveContext(Socket socket, byte[] headerBuffer, byte[] messageBuffer) { }

		public byte[] get_CurrentBuffer() { }

		public int get_CurrentExpected() { }

		public int get_CurrentOffset() { }

		public bool get_ReadingHeader() { }

		public bool get_ReadingMessage() { }

		public void Reset() { }

	}

	private static uint[] crcLookupTable; //Field offset: 0x0

	public SupportClass() { }

	public static string ByteArrayToString(byte[] list, int length = null) { }

	public static uint CalculateCrc(byte[] buffer, int offset, int length) { }

	[Obsolete("Use overloaded CalculateCrc version with offset.")]
	public static uint CalculateCrc(byte[] buffer, int length) { }

	public static string DictionaryToString(IDictionary dictionary, bool includeTypes = null) { }

	public static string DictionaryToString(NonAllocDictionary<byte, object> dictionary, bool includeTypes = null) { }

	public static List<MethodInfo> GetMethods(Type type, Type attribute) { }

	private static uint[] InitializeTable(uint polynomial) { }

	public static void WriteStackTrace(Exception throwable, TextWriter stream = null) { }

}

