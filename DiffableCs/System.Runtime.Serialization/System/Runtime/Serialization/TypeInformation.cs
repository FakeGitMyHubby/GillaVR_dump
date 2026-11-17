namespace System.Runtime.Serialization;

internal sealed class TypeInformation
{
	private string fullTypeName; //Field offset: 0x10
	private string assemblyString; //Field offset: 0x18
	private bool hasTypeForwardedFrom; //Field offset: 0x20

	internal string AssemblyString
	{
		 get { } //Length: 8
	}

	internal string FullTypeName
	{
		 get { } //Length: 8
	}

	internal TypeInformation(string fullTypeName, string assemblyString, bool hasTypeForwardedFrom) { }

	internal string get_AssemblyString() { }

	internal string get_FullTypeName() { }

}

