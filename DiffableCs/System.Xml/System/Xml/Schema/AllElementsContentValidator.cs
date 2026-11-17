namespace System.Xml.Schema;

internal sealed class AllElementsContentValidator : ContentValidator
{
	private Hashtable elements; //Field offset: 0x18
	private object[] particles; //Field offset: 0x20
	private BitSet isRequired; //Field offset: 0x28
	private int countRequired; //Field offset: 0x30

	public override bool IsEmptiable
	{
		 get { } //Length: 32
	}

	public AllElementsContentValidator(XmlSchemaContentType contentType, int size, bool isEmptiable) { }

	public bool AddElement(XmlQualifiedName name, object particle, bool isEmptiable) { }

	public override bool CompleteValidation(ValidationState context) { }

	public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly) { }

	public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet) { }

	public override bool get_IsEmptiable() { }

	public override void InitValidation(ValidationState context) { }

	public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

}

