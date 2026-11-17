namespace System.Xml;

public class XmlQualifiedName
{
	private struct NamespaceDeclaration
	{
		public string prefix; //Field offset: 0x0
		public string uri; //Field offset: 0x8
		public int scopeId; //Field offset: 0x10
		public int previousNsIndex; //Field offset: 0x14

		public void Set(string prefix, string uri, int scopeId, int previousNsIndex) { }

	}

	private static HashCodeOfStringDelegate hashCodeDelegate; //Field offset: 0x0
	public static readonly XmlQualifiedName Empty; //Field offset: 0x8
	private string name; //Field offset: 0x10
	private string ns; //Field offset: 0x18
	private int hash; //Field offset: 0x20

	public bool IsEmpty
	{
		 get { } //Length: 60
	}

	public string Name
	{
		 get { } //Length: 8
	}

	public string Namespace
	{
		 get { } //Length: 8
	}

	private static XmlQualifiedName() { }

	public XmlQualifiedName(string name, string ns) { }

	public XmlQualifiedName() { }

	public XmlQualifiedName(string name) { }

	internal void Atomize(XmlNameTable nameTable) { }

	internal XmlQualifiedName Clone() { }

	public override bool Equals(object other) { }

	public bool get_IsEmpty() { }

	public string get_Name() { }

	public string get_Namespace() { }

	public override int GetHashCode() { }

	private static HashCodeOfStringDelegate GetHashCodeDelegate() { }

	private static int GetHashCodeOfString(string s, int length, long additionalEntropy) { }

	internal void Init(string name, string ns) { }

	private static bool IsRandomizedHashingDisabled() { }

	public static bool op_Equality(XmlQualifiedName a, XmlQualifiedName b) { }

	public static bool op_Inequality(XmlQualifiedName a, XmlQualifiedName b) { }

	internal static XmlQualifiedName Parse(string s, IXmlNamespaceResolver nsmgr, out string prefix) { }

	internal void SetNamespace(string ns) { }

	public override string ToString() { }

	public static string ToString(string name, string ns) { }

	internal void Verify() { }

}

