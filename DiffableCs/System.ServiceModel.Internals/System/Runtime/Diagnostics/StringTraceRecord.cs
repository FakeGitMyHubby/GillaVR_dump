namespace System.Runtime.Diagnostics;

internal class StringTraceRecord : TraceRecord
{
	private string elementName; //Field offset: 0x10
	private string content; //Field offset: 0x18

	internal StringTraceRecord(string elementName, string content) { }

	internal override void WriteTo(XmlWriter writer) { }

}

