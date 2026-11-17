namespace System.Runtime.Serialization;

internal static class DiagnosticUtility
{
	internal static class DiagnosticTrace
	{

		internal static void TraceEvent(object[] args) { }

	}

	private class XmlObjectDataContractTypeKey
	{
		private string assemblyName; //Field offset: 0x10
		private string typeName; //Field offset: 0x18

		public XmlObjectDataContractTypeKey(string assemblyName, string typeName) { }

		public override bool Equals(object obj) { }

		public override int GetHashCode() { }

	}

	internal static bool ShouldTraceError; //Field offset: 0x0
	internal static readonly bool ShouldTraceWarning; //Field offset: 0x1
	internal static readonly bool ShouldTraceInformation; //Field offset: 0x2
	internal static bool ShouldTraceVerbose; //Field offset: 0x3

	private static DiagnosticUtility() { }

}

