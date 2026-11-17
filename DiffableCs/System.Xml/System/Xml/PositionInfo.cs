namespace System.Xml;

internal class PositionInfo : Action<DeleteFacebookResponse>
{

	public virtual int LineNumber
	{
		 get { } //Length: 8
	}

	public virtual int LinePosition
	{
		 get { } //Length: 8
	}

	public PositionInfo() { }

	public virtual int get_LineNumber() { }

	public virtual int get_LinePosition() { }

	public static PositionInfo GetPositionInfo(object o) { }

	public virtual bool HasLineInfo() { }

}

