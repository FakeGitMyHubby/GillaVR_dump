namespace System.Net;

public sealed class Cookie
{
	internal const int MaxSupportedVersion = null; //Field offset: 0x0
	internal static readonly char[] PortSplitDelimiters; //Field offset: 0x0
	internal const string SpecialAttributeLiteral = null; //Field offset: 0x0
	internal const string QuotesLiteral = null; //Field offset: 0x0
	internal const string EqualsLiteral = null; //Field offset: 0x0
	internal const string SeparatorLiteral = null; //Field offset: 0x0
	internal const string HttpOnlyAttributeName = null; //Field offset: 0x0
	internal const string VersionAttributeName = null; //Field offset: 0x0
	internal const string SecureAttributeName = null; //Field offset: 0x0
	internal const string PathAttributeName = null; //Field offset: 0x0
	internal const string MaxAgeAttributeName = null; //Field offset: 0x0
	internal const string ExpiresAttributeName = null; //Field offset: 0x0
	internal const string DomainAttributeName = null; //Field offset: 0x0
	internal const string DiscardAttributeName = null; //Field offset: 0x0
	internal const string CommentUrlAttributeName = null; //Field offset: 0x0
	internal const string CommentAttributeName = null; //Field offset: 0x0
	internal const string PortAttributeName = null; //Field offset: 0x0
	internal static readonly char[] Reserved2Name; //Field offset: 0x8
	internal static readonly char[] Reserved2Value; //Field offset: 0x10
	private static Comparer staticComparer; //Field offset: 0x18
	private string m_comment; //Field offset: 0x10
	private Uri m_commentUri; //Field offset: 0x18
	private CookieVariant m_cookieVariant; //Field offset: 0x20
	private bool m_discard; //Field offset: 0x24
	private string m_domain; //Field offset: 0x28
	private bool m_domain_implicit; //Field offset: 0x30
	private DateTime m_expires; //Field offset: 0x38
	private string m_name; //Field offset: 0x40
	private string m_path; //Field offset: 0x48
	private bool m_path_implicit; //Field offset: 0x50
	private string m_port; //Field offset: 0x58
	private bool m_port_implicit; //Field offset: 0x60
	private int[] m_port_list; //Field offset: 0x68
	private bool m_secure; //Field offset: 0x70
	[OptionalField]
	private bool m_httpOnly; //Field offset: 0x71
	private DateTime m_timeStamp; //Field offset: 0x78
	private string m_value; //Field offset: 0x80
	private int m_version; //Field offset: 0x88
	private string m_domainKey; //Field offset: 0x90
	internal bool IsQuotedVersion; //Field offset: 0x98
	internal bool IsQuotedDomain; //Field offset: 0x99

	private string _Domain
	{
		 get { } //Length: 200
	}

	private string _Path
	{
		 get { } //Length: 144
	}

	private string _Port
	{
		 get { } //Length: 196
	}

	private string _Version
	{
		 get { } //Length: 256
	}

	public string Comment
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public Uri CommentUri
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Discard
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Domain
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	internal bool DomainImplicit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string DomainKey
	{
		 get { } //Length: 28
	}

	public bool Expired
	{
		 get { } //Length: 180
		 set { } //Length: 100
	}

	public DateTime Expires
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool HttpOnly
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 352
	}

	public string Path
	{
		 get { } //Length: 8
		 set { } //Length: 64
	}

	internal bool Plain
	{
		 get { } //Length: 16
	}

	public string Port
	{
		 get { } //Length: 8
		 set { } //Length: 848
	}

	internal int[] PortList
	{
		 get { } //Length: 8
	}

	public bool Secure
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateTime TimeStamp
	{
		 get { } //Length: 8
	}

	public string Value
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	internal CookieVariant Variant
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int Version
	{
		 get { } //Length: 8
		 set { } //Length: 112
	}

	private static Cookie() { }

	public Cookie(string name, string value, string path, string domain) { }

	public Cookie() { }

	public Cookie(string name, string value) { }

	public Cookie(string name, string value, string path) { }

	internal Cookie Clone() { }

	private static bool DomainCharsTest(string name) { }

	public override bool Equals(object comparand) { }

	private string get__Domain() { }

	private string get__Path() { }

	private string get__Port() { }

	private string get__Version() { }

	public string get_Comment() { }

	public Uri get_CommentUri() { }

	public bool get_Discard() { }

	public string get_Domain() { }

	internal bool get_DomainImplicit() { }

	internal string get_DomainKey() { }

	public bool get_Expired() { }

	public DateTime get_Expires() { }

	public bool get_HttpOnly() { }

	public string get_Name() { }

	public string get_Path() { }

	internal bool get_Plain() { }

	public string get_Port() { }

	internal int[] get_PortList() { }

	public bool get_Secure() { }

	public DateTime get_TimeStamp() { }

	public string get_Value() { }

	internal CookieVariant get_Variant() { }

	public int get_Version() { }

	internal static IComparer GetComparer() { }

	public override int GetHashCode() { }

	internal bool InternalSetName(string value) { }

	private static bool IsDomainEqualToHost(string domain, string host) { }

	public void set_Comment(string value) { }

	public void set_CommentUri(Uri value) { }

	public void set_Discard(bool value) { }

	public void set_Domain(string value) { }

	internal void set_DomainImplicit(bool value) { }

	public void set_Expired(bool value) { }

	public void set_Expires(DateTime value) { }

	public void set_HttpOnly(bool value) { }

	public void set_Name(string value) { }

	public void set_Path(string value) { }

	public void set_Port(string value) { }

	public void set_Secure(bool value) { }

	public void set_Value(string value) { }

	internal void set_Variant(CookieVariant value) { }

	public void set_Version(int value) { }

	internal string ToServerString() { }

	public override string ToString() { }

	internal bool VerifySetDefaults(CookieVariant variant, Uri uri, bool isLocalDomain, string localDomain, bool set_default, bool isThrow) { }

}

