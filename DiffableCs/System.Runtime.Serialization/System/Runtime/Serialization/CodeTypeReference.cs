namespace System.Runtime.Serialization;

internal class CodeTypeReference
{
	private string baseType; //Field offset: 0x10
	private int arrayRank; //Field offset: 0x18
	private CodeTypeReference arrayElementType; //Field offset: 0x20
	[OptionalField]
	private List<CodeTypeReference> typeArguments; //Field offset: 0x28
	[OptionalField]
	private CodeTypeReferenceOptions referenceOptions; //Field offset: 0x30
	[OptionalField]
	private bool needsFixup; //Field offset: 0x34

	public string BaseType
	{
		 get { } //Length: 304
	}

	[ComVisible(False)]
	public CodeTypeReferenceOptions Options
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[ComVisible(False)]
	public List<CodeTypeReference> TypeArguments
	{
		 get { } //Length: 156
	}

	public CodeTypeReference(string typeName, CodeTypeReferenceOptions codeTypeReferenceOption) { }

	public CodeTypeReference(string typeName) { }

	public CodeTypeReference(CodeTypeReference arrayType, int rank) { }

	public string get_BaseType() { }

	public CodeTypeReferenceOptions get_Options() { }

	public List<CodeTypeReference> get_TypeArguments() { }

	private void Initialize(string typeName) { }

	private void Initialize(string typeName, CodeTypeReferenceOptions options) { }

	private string RipOffAssemblyInformationFromTypeName(string typeName) { }

	public void set_Options(CodeTypeReferenceOptions value) { }

}

