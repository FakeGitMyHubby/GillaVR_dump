namespace System;

public abstract class UriParser
{
	[Flags]
	private enum Check : int
	{
		None = null,
		EscapedCanonical = null,
		DisplayCanonical = null,
		DotSlashAttn = null,
		DotSlashEscaped = null,
		BackslashInPath = null,
		ReservedFound = null,
		NotIriCanonical = null,
		FoundNonAscii = null,
	}

	private enum UriQuirksVersion : int
	{
		V2 = null,
		V3 = null,
	}

	private static readonly Dictionary<string, UriParser> m_Table; //Field offset: 0x0
	private static Dictionary<string, UriParser> m_TempTable; //Field offset: 0x8
	internal static UriParser HttpUri; //Field offset: 0x10
	internal static UriParser HttpsUri; //Field offset: 0x18
	internal static UriParser WsUri; //Field offset: 0x20
	internal static UriParser WssUri; //Field offset: 0x28
	internal static UriParser FtpUri; //Field offset: 0x30
	internal static UriParser FileUri; //Field offset: 0x38
	internal static UriParser GopherUri; //Field offset: 0x40
	internal static UriParser NntpUri; //Field offset: 0x48
	internal static UriParser NewsUri; //Field offset: 0x50
	internal static UriParser MailToUri; //Field offset: 0x58
	internal static UriParser UuidUri; //Field offset: 0x60
	internal static UriParser TelnetUri; //Field offset: 0x68
	internal static UriParser LdapUri; //Field offset: 0x70
	internal static UriParser NetTcpUri; //Field offset: 0x78
	internal static UriParser NetPipeUri; //Field offset: 0x80
	internal static UriParser VsMacrosUri; //Field offset: 0x88
	private static readonly UriQuirksVersion s_QuirksVersion; //Field offset: 0x90
	private static readonly UriSyntaxFlags HttpSyntaxFlags; //Field offset: 0x94
	private static readonly UriSyntaxFlags FileSyntaxFlags; //Field offset: 0x98
	private UriSyntaxFlags m_Flags; //Field offset: 0x10
	private UriSyntaxFlags m_UpdatableFlags; //Field offset: 0x14
	private bool m_UpdatableFlagsUsed; //Field offset: 0x18
	private int m_Port; //Field offset: 0x1C
	private string m_Scheme; //Field offset: 0x20

	internal int DefaultPort
	{
		 get { } //Length: 8
	}

	internal UriSyntaxFlags Flags
	{
		 get { } //Length: 8
	}

	internal bool IsSimple
	{
		 get { } //Length: 12
	}

	internal string SchemeName
	{
		 get { } //Length: 8
	}

	internal static bool ShouldUseLegacyV2Quirks
	{
		 get { } //Length: 96
	}

	private static UriParser() { }

	internal UriParser(UriSyntaxFlags flags) { }

	internal static UriParser FindOrFetchAsUnknownV1Syntax(string lwrCaseScheme) { }

	internal int get_DefaultPort() { }

	internal UriSyntaxFlags get_Flags() { }

	internal bool get_IsSimple() { }

	internal string get_SchemeName() { }

	internal static bool get_ShouldUseLegacyV2Quirks() { }

	protected virtual string GetComponents(Uri uri, UriComponents components, UriFormat format) { }

	internal static UriParser GetSyntax(string lwrCaseScheme) { }

	internal bool InFact(UriSyntaxFlags flags) { }

	protected virtual void InitializeAndValidate(Uri uri, out UriFormatException parsingError) { }

	internal string InternalGetComponents(Uri thisUri, UriComponents uriComponents, UriFormat uriFormat) { }

	internal bool InternalIsBaseOf(Uri thisBaseUri, Uri uriLink) { }

	internal bool InternalIsWellFormedOriginalString(Uri thisUri) { }

	internal UriParser InternalOnNewUri() { }

	internal string InternalResolve(Uri thisBaseUri, Uri uriLink, out UriFormatException parsingError) { }

	internal void InternalValidate(Uri thisUri, out UriFormatException parsingError) { }

	internal bool IsAllSet(UriSyntaxFlags flags) { }

	protected virtual bool IsBaseOf(Uri baseUri, Uri relativeUri) { }

	private bool IsFullMatch(UriSyntaxFlags flags, UriSyntaxFlags expected) { }

	protected virtual bool IsWellFormedOriginalString(Uri uri) { }

	internal bool NotAny(UriSyntaxFlags flags) { }

	protected virtual UriParser OnNewUri() { }

	protected virtual string Resolve(Uri baseUri, Uri relativeUri, out UriFormatException parsingError) { }

}

