namespace System;

[TypeConverter(typeof(UriTypeConverter))]
public class Uri : T
{
	[CompilerGenerated]
	private sealed class <ReadReverseRdns>d__21 : T, TWebSocketReceiveResult, T, U, T
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<string, string> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		private X500DistinguishedName name; //Field offset: 0x30
		public X500DistinguishedName <>3__name; //Field offset: 0x38
		private Stack<DerSequenceReader> <rdnReaders>5__2; //Field offset: 0x40
		private DerSequenceReader <rdnReader>5__3; //Field offset: 0x48

		private KeyValuePair<string, string> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 92
		}

		[DebuggerHidden]
		public <ReadReverseRdns>d__21(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<KeyValuePair<string, string>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.String>>.GetEnumerator() { }

		[DebuggerHidden]
		private KeyValuePair<string, string> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[Flags]
	private enum Flags : ulong
	{
		Zero = null,
		SchemeNotCanonical = null,
		UserNotCanonical = null,
		HostNotCanonical = null,
		PortNotCanonical = null,
		PathNotCanonical = null,
		QueryNotCanonical = null,
		FragmentNotCanonical = null,
		CannotDisplayCanonical = null,
		E_UserNotCanonical = null,
		E_HostNotCanonical = null,
		E_PortNotCanonical = null,
		E_PathNotCanonical = null,
		E_QueryNotCanonical = null,
		E_FragmentNotCanonical = null,
		E_CannotDisplayCanonical = null,
		ShouldBeCompressed = null,
		FirstSlashAbsent = null,
		BackslashInPath = null,
		IndexMask = null,
		HostTypeMask = null,
		HostNotParsed = null,
		IPv6HostType = null,
		IPv4HostType = null,
		DnsHostType = null,
		UncHostType = null,
		BasicHostType = null,
		UnusedHostType = null,
		UnknownHostType = null,
		UserEscaped = null,
		AuthorityFound = null,
		HasUserInfo = null,
		LoopbackHost = null,
		NotDefaultPort = null,
		UserDrivenParsing = null,
		CanonicalDnsHost = null,
		ErrorOrParsingRecursion = null,
		DosPath = null,
		UncPath = null,
		ImplicitFile = null,
		MinimalUriInfoSet = null,
		AllUriInfoSet = null,
		IdnHost = null,
		HasUnicode = null,
		HostUnicodeNormalized = null,
		RestUnicodeNormalized = null,
		UnicodeHost = null,
		IntranetUri = null,
		UseOrigUncdStrOffset = null,
		UserIriCanonical = null,
		PathIriCanonical = null,
		QueryIriCanonical = null,
		FragmentIriCanonical = null,
		IriCanonical = null,
		CompressedSlashes = null,
	}

	private class MoreInfo
	{
		public string Path; //Field offset: 0x10
		public string Query; //Field offset: 0x18
		public string Fragment; //Field offset: 0x20
		public string AbsoluteUri; //Field offset: 0x28
		public int Hash; //Field offset: 0x30
		public string RemoteUrl; //Field offset: 0x38

		public MoreInfo() { }

	}

	private struct Offset
	{
		public ushort Scheme; //Field offset: 0x0
		public ushort User; //Field offset: 0x2
		public ushort Host; //Field offset: 0x4
		public ushort PortValue; //Field offset: 0x6
		public ushort Path; //Field offset: 0x8
		public ushort Query; //Field offset: 0xA
		public ushort Fragment; //Field offset: 0xC
		public ushort End; //Field offset: 0xE

	}

	private class UriInfo
	{
		public string Host; //Field offset: 0x10
		public string ScopeId; //Field offset: 0x18
		public string String; //Field offset: 0x20
		public Offset Offset; //Field offset: 0x28
		public string DnsSafeHost; //Field offset: 0x38
		public MoreInfo MoreInfo; //Field offset: 0x40

		public UriInfo() { }

	}

	public static readonly string UriSchemeFile; //Field offset: 0x0
	public static readonly string UriSchemeFtp; //Field offset: 0x8
	public static readonly string UriSchemeGopher; //Field offset: 0x10
	public static readonly string UriSchemeHttp; //Field offset: 0x18
	public static readonly string UriSchemeHttps; //Field offset: 0x20
	internal static readonly string UriSchemeWs; //Field offset: 0x28
	internal static readonly string UriSchemeWss; //Field offset: 0x30
	public static readonly string UriSchemeMailto; //Field offset: 0x38
	public static readonly string UriSchemeNews; //Field offset: 0x40
	public static readonly string UriSchemeNntp; //Field offset: 0x48
	public static readonly string UriSchemeNetTcp; //Field offset: 0x50
	public static readonly string UriSchemeNetPipe; //Field offset: 0x58
	public static readonly string SchemeDelimiter; //Field offset: 0x60
	private static bool s_ConfigInitialized; //Field offset: 0x68
	private static bool s_ConfigInitializing; //Field offset: 0x69
	private static UriIdnScope s_IdnScope; //Field offset: 0x6C
	private static bool s_IriParsing; //Field offset: 0x70
	private static bool useDotNetRelativeOrAbsolute; //Field offset: 0x71
	internal static readonly bool IsWindowsFileSystem; //Field offset: 0x72
	private static object s_initLock; //Field offset: 0x78
	internal static readonly char[] HexLowerChars; //Field offset: 0x80
	private static readonly char[] _WSchars; //Field offset: 0x88
	private string m_String; //Field offset: 0x10
	private string m_originalUnicodeString; //Field offset: 0x18
	private UriParser m_Syntax; //Field offset: 0x20
	private string m_DnsSafeHost; //Field offset: 0x28
	private Flags m_Flags; //Field offset: 0x30
	private UriInfo m_Info; //Field offset: 0x38
	private bool m_iriParsing; //Field offset: 0x40

	public string AbsolutePath
	{
		 get { } //Length: 192
	}

	public string AbsoluteUri
	{
		 get { } //Length: 288
	}

	private bool AllowIdn
	{
		 get { } //Length: 188
	}

	public string Authority
	{
		 get { } //Length: 108
	}

	public string DnsSafeHost
	{
		 get { } //Length: 584
	}

	public string Fragment
	{
		 get { } //Length: 292
	}

	internal bool HasAuthority
	{
		 get { } //Length: 12
	}

	public string Host
	{
		 get { } //Length: 108
	}

	public UriHostNameType HostNameType
	{
		 get { } //Length: 252
	}

	private Flags HostType
	{
		 get { } //Length: 12
	}

	public string IdnHost
	{
		 get { } //Length: 48
	}

	private static object InitializeLock
	{
		 get { } //Length: 204
	}

	public bool IsAbsoluteUri
	{
		 get { } //Length: 16
	}

	public bool IsDefaultPort
	{
		 get { } //Length: 168
	}

	private bool IsDosPath
	{
		 get { } //Length: 12
	}

	public bool IsFile
	{
		 get { } //Length: 192
	}

	private bool IsImplicitFile
	{
		 get { } //Length: 12
	}

	public bool IsLoopback
	{
		 get { } //Length: 128
	}

	private bool IsNotAbsoluteUri
	{
		 get { } //Length: 16
	}

	public bool IsUnc
	{
		 get { } //Length: 108
	}

	private bool IsUncOrDosPath
	{
		 get { } //Length: 16
	}

	private bool IsUncPath
	{
		 get { } //Length: 12
	}

	public string LocalPath
	{
		 get { } //Length: 100
	}

	public string OriginalString
	{
		 get { } //Length: 40
	}

	private bool OriginalStringSwitched
	{
		 get { } //Length: 72
	}

	public string PathAndQuery
	{
		 get { } //Length: 200
	}

	public int Port
	{
		 get { } //Length: 196
	}

	private string PrivateAbsolutePath
	{
		 get { } //Length: 204
	}

	public string Query
	{
		 get { } //Length: 292
	}

	public string Scheme
	{
		 get { } //Length: 104
	}

	private ushort SecuredPathIndex
	{
		 get { } //Length: 84
	}

	public string[] Segments
	{
		 get { } //Length: 480
	}

	private UriParser Syntax
	{
		 get { } //Length: 8
	}

	internal bool UserDrivenParsing
	{
		 get { } //Length: 12
	}

	public bool UserEscaped
	{
		 get { } //Length: 12
	}

	public string UserInfo
	{
		 get { } //Length: 108
	}

	private static Uri() { }

	private Uri(Flags flags, UriParser uriParser, string uri) { }

	protected Uri(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public Uri(Uri baseUri, Uri relativeUri) { }

	public Uri(Uri baseUri, string relativeUri) { }

	public Uri(string uriString, UriKind uriKind) { }

	public Uri(string uriString) { }

	private bool AllowIdnStatic(UriParser syntax, Flags flags) { }

	internal static int CalculateCaseInsensitiveHashCode(string text) { }

	private ushort CheckAuthorityHelper(char* pString, ushort idx, ushort length, ref ParsingError err, ref Flags flags, UriParser syntax, ref string newHost) { }

	private void CheckAuthorityHelperHandleAnyHostIri(char* pString, int startInput, int end, bool iriParsing, bool hasUnicode, UriParser syntax, ref Flags flags, ref string newHost, ref ParsingError err) { }

	private void CheckAuthorityHelperHandleDnsIri(char* pString, ushort start, int end, int startInput, bool iriParsing, bool hasUnicode, UriParser syntax, string userInfoString, ref Flags flags, ref bool justNormalized, ref string newHost, ref ParsingError err) { }

	private Check CheckCanonical(char* str, ref ushort idx, ushort end, char delim) { }

	private static bool CheckForColonInFirstPathSegment(string uriString) { }

	private bool CheckForConfigLoad(string data) { }

	private bool CheckForEscapedUnreserved(string data) { }

	private bool CheckForUnicode(string data) { }

	public static UriHostNameType CheckHostName(string name) { }

	private static bool CheckKnownSchemes(long* lptr, ushort nChars, ref UriParser syntax) { }

	private static ParsingError CheckSchemeSyntax(char* ptr, ushort length, ref UriParser syntax) { }

	private static string CombineUri(Uri basePart, string relativePart, UriFormat uriFormat) { }

	private static char[] Compress(char[] dest, ushort start, ref int destLength, UriParser syntax) { }

	internal static Uri CreateHelper(string uriString, bool dontEscape, UriKind uriKind, ref UriFormatException e) { }

	private void CreateHostString() { }

	private static string CreateHostStringHelper(string str, ushort idx, ushort end, ref Flags flags, ref string scopeId) { }

	private void CreateThis(string uri, bool dontEscape, UriKind uriKind) { }

	private void CreateThisFromUri(Uri otherUri) { }

	private void CreateUri(Uri baseUri, string relativeUri, bool dontEscape) { }

	private void CreateUriInfo(Flags cF) { }

	private void EnsureHostString(bool allowDnsOptimization) { }

	private void EnsureParseRemaining() { }

	private UriInfo EnsureUriInfo() { }

	public override bool Equals(object comparand) { }

	public static string EscapeDataString(string stringToEscape) { }

	internal string EscapeUnescapeIri(string input, int start, int end, UriComponents component) { }

	private void FindEndOfComponent(char* str, ref ushort idx, ushort end, char delim) { }

	private void FindEndOfComponent(string input, ref ushort idx, ushort end, char delim) { }

	public static int FromHex(char digit) { }

	public string get_AbsolutePath() { }

	public string get_AbsoluteUri() { }

	private bool get_AllowIdn() { }

	public string get_Authority() { }

	public string get_DnsSafeHost() { }

	public string get_Fragment() { }

	internal bool get_HasAuthority() { }

	public string get_Host() { }

	public UriHostNameType get_HostNameType() { }

	private Flags get_HostType() { }

	public string get_IdnHost() { }

	private static object get_InitializeLock() { }

	public bool get_IsAbsoluteUri() { }

	public bool get_IsDefaultPort() { }

	private bool get_IsDosPath() { }

	public bool get_IsFile() { }

	private bool get_IsImplicitFile() { }

	public bool get_IsLoopback() { }

	private bool get_IsNotAbsoluteUri() { }

	public bool get_IsUnc() { }

	private bool get_IsUncOrDosPath() { }

	private bool get_IsUncPath() { }

	public string get_LocalPath() { }

	public string get_OriginalString() { }

	private bool get_OriginalStringSwitched() { }

	public string get_PathAndQuery() { }

	public int get_Port() { }

	private string get_PrivateAbsolutePath() { }

	public string get_Query() { }

	public string get_Scheme() { }

	private ushort get_SecuredPathIndex() { }

	public string[] get_Segments() { }

	private UriParser get_Syntax() { }

	internal bool get_UserDrivenParsing() { }

	public bool get_UserEscaped() { }

	public string get_UserInfo() { }

	private char[] GetCanonicalPath(char[] dest, ref int pos, UriFormat formatAs) { }

	private static ParsingError GetCombinedString(Uri baseUri, string relativeStr, bool dontEscape, ref string result) { }

	public string GetComponents(UriComponents components, UriFormat format) { }

	internal string GetComponentsHelper(UriComponents uriComponents, UriFormat uriFormat) { }

	private string GetEscapedParts(UriComponents uriParts) { }

	private static UriFormatException GetException(ParsingError err) { }

	public override int GetHashCode() { }

	private void GetHostViaCustomSyntax() { }

	private string GetLocalPath() { }

	protected void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	internal string GetParts(UriComponents uriParts, UriFormat formatAs) { }

	private string GetRelativeSerializationString(UriFormat format) { }

	private string GetUnescapedParts(UriComponents uriParts, UriFormat formatAs) { }

	private string GetUriPartsFromUserString(UriComponents uriParts) { }

	private bool InFact(Flags flags) { }

	private void InitializeUri(ParsingError err, UriKind uriKind, out UriFormatException e) { }

	private static void InitializeUriConfig() { }

	internal static string InternalEscapeString(string rawString) { }

	internal bool InternalIsWellFormedOriginalString() { }

	internal static bool IriParsingStatic(UriParser syntax) { }

	private static bool IsAsciiLetter(char character) { }

	internal static bool IsAsciiLetterOrDigit(char character) { }

	public bool IsBaseOf(Uri uri) { }

	internal bool IsBaseOfHelper(Uri uriLink) { }

	internal static bool IsBidiControlCharacter(char ch) { }

	internal static bool IsGenDelim(char ch) { }

	public static bool IsHexDigit(char character) { }

	private bool IsIntranet(string schemeHost) { }

	private static bool IsLWS(char ch) { }

	public bool IsWellFormedOriginalString() { }

	public static bool IsWellFormedUriString(string uriString, UriKind uriKind) { }

	private bool NotAny(Flags flags) { }

	public static bool op_Equality(Uri uri1, Uri uri2) { }

	public static bool op_Inequality(Uri uri1, Uri uri2) { }

	internal UriFormatException ParseMinimal() { }

	private void ParseRemaining() { }

	private static ParsingError ParseScheme(string uriString, ref Flags flags, ref UriParser syntax) { }

	private static ushort ParseSchemeCheckImplicitFile(char* uriString, ushort length, ref ParsingError err, ref Flags flags, ref UriParser syntax) { }

	private ParsingError PrivateParseMinimal() { }

	private void PrivateParseMinimalIri(string newHost, ushort idx) { }

	private string ReCreateParts(UriComponents parts, ushort nonCanonical, UriFormat formatAs) { }

	internal static Uri ResolveHelper(Uri baseUri, Uri relativeUri, ref string newUriString, ref bool userEscaped, out UriFormatException e) { }

	private void SetUserDrivenParsing() { }

	private static bool StaticInFact(Flags allFlags, Flags checkFlags) { }

	private static bool StaticIsFile(UriParser syntax) { }

	private static bool StaticNotAny(Flags allFlags, Flags checkFlags) { }

	internal static string StripBidiControlCharacter(char* strToClean, int start, int length) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public override string ToString() { }

	public static bool TryCreate(Uri baseUri, Uri relativeUri, out Uri result) { }

	public static bool TryCreate(Uri baseUri, string relativeUri, out Uri result) { }

	public static bool TryCreate(string uriString, UriKind uriKind, out Uri result) { }

	public static string UnescapeDataString(string stringToUnescape) { }

	private static void UnescapeOnly(char* pch, int start, ref int end, char ch1, char ch2, char ch3) { }

}

