//Type is in global namespace

private class NamespaceDeclaration
{
	public string prefix; //Field offset: 0x10
	public XNamespace ns; //Field offset: 0x18
	public int scope; //Field offset: 0x20
	public NamespaceDeclaration prev; //Field offset: 0x28

	public NamespaceDeclaration() { }

}

