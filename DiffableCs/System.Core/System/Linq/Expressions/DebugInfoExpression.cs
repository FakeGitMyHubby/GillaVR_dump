namespace System.Linq.Expressions;

public class DebugInfoExpression : Expression
{
	private readonly SymbolDocumentInfo <Document>k__BackingField; //Field offset: 0x10

	public SymbolDocumentInfo Document
	{
		 get { } //Length: 8
	}

	public virtual int EndLine
	{
		 get { } //Length: 40
	}

	public virtual bool IsClear
	{
		 get { } //Length: 40
	}

	public virtual int StartLine
	{
		 get { } //Length: 40
	}

	public SymbolDocumentInfo get_Document() { }

	public virtual int get_EndLine() { }

	public virtual bool get_IsClear() { }

	public virtual int get_StartLine() { }

}

