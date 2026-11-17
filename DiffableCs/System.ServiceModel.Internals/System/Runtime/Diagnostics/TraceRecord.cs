namespace System.Runtime.Diagnostics;

internal class TraceRecord
{

	public TraceRecord() { }

	internal virtual void WriteTo(XmlWriter writer) { }

}

