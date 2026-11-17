namespace System.Net;

[ComVisible(True)]
[DefaultMember("Item")]
public class WebHeaderCollection : NameValueCollection, T4
{
	private enum EncodingType : int
	{
		Primary = null,
		Secondary = null,
	}

	internal static class HeaderEncoding
	{

		[FriendAccessAllowed]
		internal static string DecodeUtf8FromString(string input) { }

		internal static int GetByteCount(string myString) { }

		internal static void GetBytes(string myString, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

		internal static byte[] GetBytes(string myString) { }

		internal static string GetString(byte[] bytes, int byteIndex, int byteCount) { }

		internal static string GetString(byte* pBytes, int byteCount) { }

	}

	private const int ApproxAveHeaderLineSize = null; //Field offset: 0x0
	private const int c_XPoweredBy = null; //Field offset: 0x0
	private const int c_XAspNetVersion = null; //Field offset: 0x0
	private const int c_WwwAuthenticate = null; //Field offset: 0x0
	private const int c_Via = null; //Field offset: 0x0
	private const int c_Server = null; //Field offset: 0x0
	private const int c_SetCookie = null; //Field offset: 0x0
	private const int c_SetCookie2 = null; //Field offset: 0x0
	private const int c_P3P = null; //Field offset: 0x0
	private const int c_ProxyAuthenticate = null; //Field offset: 0x0
	private const int c_Location = null; //Field offset: 0x0
	private const int c_ETag = null; //Field offset: 0x0
	private const int c_LastModified = null; //Field offset: 0x0
	private const int c_Date = null; //Field offset: 0x0
	private const int c_ContentType = null; //Field offset: 0x0
	private const int c_CacheControl = null; //Field offset: 0x0
	private const int c_ContentLength = null; //Field offset: 0x0
	private const int c_AcceptRanges = null; //Field offset: 0x0
	private static readonly HeaderInfoTable HInfo; //Field offset: 0x0
	private const int ApproxHighAvgNumHeaders = null; //Field offset: 0x0
	private const int c_Expires = null; //Field offset: 0x0
	private static readonly string[] s_CommonHeaderNames; //Field offset: 0x8
	private static readonly sbyte[] s_CommonHeaderHints; //Field offset: 0x10
	private static readonly char[] HttpTrimCharacters; //Field offset: 0x18
	private static RfcChar[] RfcCharMap; //Field offset: 0x20
	private string[] m_CommonHeaders; //Field offset: 0x68
	private int m_NumCommonHeaders; //Field offset: 0x70
	private NameValueCollection m_InnerCollection; //Field offset: 0x78
	private WebHeaderCollectionType m_Type; //Field offset: 0x80

	public override string[] AllKeys
	{
		 get { } //Length: 48
	}

	private bool AllowHttpRequestHeader
	{
		 get { } //Length: 68
	}

	internal bool AllowHttpResponseHeader
	{
		 get { } //Length: 72
	}

	internal string CacheControl
	{
		 get { } //Length: 172
	}

	internal string ContentLength
	{
		 get { } //Length: 172
	}

	internal string ContentType
	{
		 get { } //Length: 172
	}

	public override int Count
	{
		 get { } //Length: 48
	}

	internal string Date
	{
		 get { } //Length: 172
	}

	internal string ETag
	{
		 get { } //Length: 172
	}

	internal string Expires
	{
		 get { } //Length: 172
	}

	private NameValueCollection InnerCollection
	{
		 get { } //Length: 168
	}

	public string Item
	{
		 get { } //Length: 240
		 set { } //Length: 256
	}

	public string Item
	{
		 get { } //Length: 316
		 set { } //Length: 480
	}

	public override KeysCollection Keys
	{
		 get { } //Length: 48
	}

	internal string LastModified
	{
		 get { } //Length: 172
	}

	internal string Location
	{
		 get { } //Length: 168
	}

	internal string ProxyAuthenticate
	{
		 get { } //Length: 172
	}

	internal string Server
	{
		 get { } //Length: 172
	}

	internal string SetCookie
	{
		 get { } //Length: 172
	}

	internal string SetCookie2
	{
		 get { } //Length: 172
	}

	internal string Via
	{
		 get { } //Length: 172
	}

	private static WebHeaderCollection() { }

	protected WebHeaderCollection(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	internal WebHeaderCollection(NameValueCollection cc) { }

	internal WebHeaderCollection(WebHeaderCollectionType type) { }

	public WebHeaderCollection() { }

	public void Add(string header) { }

	public override void Add(string name, string value) { }

	public void Add(HttpResponseHeader header, string value) { }

	public void Add(HttpRequestHeader header, string value) { }

	internal void AddInternal(string name, string value) { }

	private void AddInternalNotCommon(string name, string value) { }

	protected void AddWithoutValidate(string headerName, string headerValue) { }

	internal static bool AllowMultiValues(string name) { }

	internal void ChangeInternal(string name, string value) { }

	internal static string CheckBadChars(string name, bool isHeaderValue) { }

	internal void CheckUpdate(string name, string value) { }

	public override void Clear() { }

	internal static bool ContainsNonAsciiChars(string token) { }

	public override string Get(int index) { }

	public override string Get(string name) { }

	public override string[] get_AllKeys() { }

	private bool get_AllowHttpRequestHeader() { }

	internal bool get_AllowHttpResponseHeader() { }

	internal string get_CacheControl() { }

	internal string get_ContentLength() { }

	internal string get_ContentType() { }

	public override int get_Count() { }

	internal string get_Date() { }

	internal string get_ETag() { }

	internal string get_Expires() { }

	private NameValueCollection get_InnerCollection() { }

	public string get_Item(HttpResponseHeader header) { }

	public string get_Item(HttpRequestHeader header) { }

	public override KeysCollection get_Keys() { }

	internal string get_LastModified() { }

	internal string get_Location() { }

	internal string get_ProxyAuthenticate() { }

	internal string get_Server() { }

	internal string get_SetCookie() { }

	internal string get_SetCookie2() { }

	internal string get_Via() { }

	internal static string GetAsString(NameValueCollection cc, bool winInetCompat, bool forTrace) { }

	public override IEnumerator GetEnumerator() { }

	public override string GetKey(int index) { }

	public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public override string[] GetValues(int index) { }

	public override string[] GetValues(string header) { }

	internal override bool InternalHasKeys() { }

	public static bool IsRestricted(string headerName, bool response) { }

	public static bool IsRestricted(string headerName) { }

	internal static bool IsValidToken(string token) { }

	private void NormalizeCommonHeaders() { }

	public override void OnDeserialization(object sender) { }

	internal DataParseStatus ParseHeaders(byte[] buffer, int size, ref int unparsed, ref int totalResponseHeadersLength, int maximumResponseHeadersLength, ref WebParseError parseError) { }

	internal DataParseStatus ParseHeadersStrict(byte[] buffer, int size, ref int unparsed, ref int totalResponseHeadersLength, int maximumResponseHeadersLength, ref WebParseError parseError) { }

	public void Remove(HttpResponseHeader header) { }

	public void Remove(HttpRequestHeader header) { }

	public override void Remove(string name) { }

	internal void RemoveInternal(string name) { }

	public override void Set(string name, string value) { }

	public void Set(HttpRequestHeader header, string value) { }

	public void Set(HttpResponseHeader header, string value) { }

	public void set_Item(HttpResponseHeader header, string value) { }

	public void set_Item(HttpRequestHeader header, string value) { }

	internal void SetAddVerified(string name, string value) { }

	internal void SetInternal(string name, string value) { }

	internal void SetInternal(HttpResponseHeader header, string value) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	internal void ThrowOnRestrictedHeader(string headerName) { }

	public byte[] ToByteArray() { }

	public override string ToString() { }

	internal string ToString(bool forTrace) { }

}

