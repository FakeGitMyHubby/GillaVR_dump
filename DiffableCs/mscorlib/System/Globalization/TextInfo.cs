namespace System.Globalization;

[ComVisible(True)]
public class TextInfo : T, T
{
	internal static TextInfo s_Invariant; //Field offset: 0x0
	[OptionalField(VersionAdded = 2)]
	private bool m_isReadOnly; //Field offset: 0x10
	[OptionalField(VersionAdded = 3)]
	private string m_cultureName; //Field offset: 0x18
	private CultureData m_cultureData; //Field offset: 0x20
	private string m_textInfoName; //Field offset: 0x28
	private Nullable<bool> m_IsAsciiCasingSameAsInvariant; //Field offset: 0x30
	[OptionalField(VersionAdded = 2)]
	private string customCultureName; //Field offset: 0x38
	[OptionalField(VersionAdded = 1)]
	internal bool m_useUserOverride; //Field offset: 0x40
	[OptionalField(VersionAdded = 1)]
	internal int m_win32LangID; //Field offset: 0x44

	[ComVisible(False)]
	public string CultureName
	{
		 get { } //Length: 8
	}

	internal static TextInfo Invariant
	{
		 get { } //Length: 164
	}

	private bool IsAsciiCasingSameAsInvariant
	{
		 get { } //Length: 260
	}

	[ComVisible(False)]
	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	internal TextInfo() { }

	internal TextInfo(CultureData cultureData) { }

	private static int AddNonLetter(ref StringBuilder result, ref string input, int inputIndex, int charLen) { }

	private int AddTitlecaseLetter(ref StringBuilder result, ref string input, int inputIndex, int charLen) { }

	internal void ChangeCase(ReadOnlySpan<char> source, Span<char> destination, bool toUpper) { }

	[ComVisible(False)]
	public virtual object Clone() { }

	public override bool Equals(object obj) { }

	public string get_CultureName() { }

	internal static TextInfo get_Invariant() { }

	private bool get_IsAsciiCasingSameAsInvariant() { }

	public bool get_IsReadOnly() { }

	public override int GetHashCode() { }

	private static bool IsAscii(char c) { }

	private static bool IsLetterCategory(UnicodeCategory uc) { }

	private static bool IsWordSeparator(UnicodeCategory category) { }

	private void OnDeserialized() { }

	[OnDeserialized]
	private void OnDeserialized(StreamingContext ctx) { }

	[OnDeserializing]
	private void OnDeserializing(StreamingContext ctx) { }

	[OnSerializing]
	private void OnSerializing(StreamingContext ctx) { }

	[ComVisible(False)]
	public static TextInfo ReadOnly(TextInfo textInfo) { }

	internal void SetReadOnlyState(bool readOnly) { }

	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	public virtual string ToLower(string str) { }

	public virtual char ToLower(char c) { }

	private static char ToLowerAsciiInvariant(char c) { }

	private string ToLowerInternal(string str) { }

	private char ToLowerInternal(char c) { }

	public override string ToString() { }

	public string ToTitleCase(string str) { }

	public virtual string ToUpper(string str) { }

	public virtual char ToUpper(char c) { }

	internal void ToUpperAsciiInvariant(ReadOnlySpan<char> source, Span<char> destination) { }

	internal static char ToUpperAsciiInvariant(char c) { }

	private string ToUpperInternal(string str) { }

	private char ToUpperInternal(char c) { }

}

