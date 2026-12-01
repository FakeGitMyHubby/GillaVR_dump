namespace UnityEngine.UIElements;

internal class UxmlObjectAsset : UxmlAsset
{
	private bool m_IsField; //Field offset: 0x58

	public bool isField
	{
		 get { } //Length: 8
	}

	public UxmlObjectAsset(string fullTypeNameOrFieldName, bool isField, UxmlNamespaceDefinition xmlNamespace = null) { }

	internal override bool Accepts(UxmlAsset asset, out string errorMessage) { }

	public bool get_isField() { }

	public override string ToString() { }

}

