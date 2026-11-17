namespace MS.Internal.Xml.XPath;

internal sealed class XPathScanner
{
	private class ParamInfo
	{
		private FunctionType _ftype; //Field offset: 0x10
		private int _minargs; //Field offset: 0x14
		private int _maxargs; //Field offset: 0x18
		private XPathResultType[] _argTypes; //Field offset: 0x20

		public XPathResultType[] ArgTypes
		{
			 get { } //Length: 8
		}

		public FunctionType FType
		{
			 get { } //Length: 8
		}

		public int Maxargs
		{
			 get { } //Length: 8
		}

		public int Minargs
		{
			 get { } //Length: 8
		}

		internal ParamInfo(FunctionType ftype, int minargs, int maxargs, XPathResultType[] argTypes) { }

		public XPathResultType[] get_ArgTypes() { }

		public FunctionType get_FType() { }

		public int get_Maxargs() { }

		public int get_Minargs() { }

	}

	private string _xpathExpr; //Field offset: 0x10
	private int _xpathExprIndex; //Field offset: 0x18
	private LexKind _kind; //Field offset: 0x1C
	private char _currentChar; //Field offset: 0x20
	private string _name; //Field offset: 0x28
	private string _prefix; //Field offset: 0x30
	private string _stringValue; //Field offset: 0x38
	private double _numberValue; //Field offset: 0x40
	private bool _canBeFunction; //Field offset: 0x48
	private XmlCharType _xmlCharType; //Field offset: 0x50

	public bool CanBeFunction
	{
		 get { } //Length: 8
	}

	private char CurrentChar
	{
		 get { } //Length: 8
	}

	public LexKind Kind
	{
		 get { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
	}

	public double NumberValue
	{
		 get { } //Length: 8
	}

	public string Prefix
	{
		 get { } //Length: 8
	}

	public string SourceText
	{
		 get { } //Length: 8
	}

	public string StringValue
	{
		 get { } //Length: 8
	}

	public XPathScanner(string xpathExpr) { }

	public bool get_CanBeFunction() { }

	private char get_CurrentChar() { }

	public LexKind get_Kind() { }

	public string get_Name() { }

	public double get_NumberValue() { }

	public string get_Prefix() { }

	public string get_SourceText() { }

	public string get_StringValue() { }

	private bool NextChar() { }

	public bool NextLex() { }

	private double ScanFraction() { }

	private string ScanName() { }

	private double ScanNumber() { }

	private string ScanString() { }

	private void SkipSpace() { }

}

