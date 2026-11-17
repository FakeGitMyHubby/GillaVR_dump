namespace System.Xml;

internal class ReaderPositionInfo : PositionInfo
{
	private IXmlLineInfo lineInfo; //Field offset: 0x10

	public override int LineNumber
	{
		 get { } //Length: 164
	}

	public override int LinePosition
	{
		 get { } //Length: 164
	}

	public ReaderPositionInfo(IXmlLineInfo lineInfo) { }

	public override int get_LineNumber() { }

	public override int get_LinePosition() { }

	public override bool HasLineInfo() { }

}

