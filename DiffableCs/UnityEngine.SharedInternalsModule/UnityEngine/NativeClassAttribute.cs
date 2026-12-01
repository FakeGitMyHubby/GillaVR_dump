namespace UnityEngine;

internal sealed class NativeClassAttribute : Attribute
{
	private string <QualifiedNativeName>k__BackingField; //Field offset: 0x10
	private string <Declaration>k__BackingField; //Field offset: 0x18

	private string Declaration
	{
		 set { } //Length: 8
	}

	private string QualifiedNativeName
	{
		 set { } //Length: 8
	}

	public NativeClassAttribute(string qualifiedCppName) { }

	public NativeClassAttribute(string qualifiedCppName, string declaration) { }

	private void set_Declaration(string value) { }

	private void set_QualifiedNativeName(string value) { }

}

