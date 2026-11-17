namespace System.Runtime.Diagnostics;

internal class DictionaryTraceRecord : TraceRecord
{
	private IDictionary dictionary; //Field offset: 0x10

	internal DictionaryTraceRecord(IDictionary dictionary) { }

	internal override void WriteTo(XmlWriter xml) { }

}

