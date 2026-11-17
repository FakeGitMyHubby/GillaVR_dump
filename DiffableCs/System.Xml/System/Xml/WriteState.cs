namespace System.Xml;

public enum WriteState : int
{
	Start = null,
	Prolog = null,
	Element = null,
	Attribute = null,
	Content = null,
	Closed = null,
	Error = null,
}

