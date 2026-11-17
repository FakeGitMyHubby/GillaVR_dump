namespace System.Xml.Schema;

internal class AutoValidator : BaseValidator
{

	public override bool PreserveWhitespace
	{
		 get { } //Length: 8
	}

	public AutoValidator(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling) { }

	public override void CompleteValidation() { }

	private ValidationType DetectValidationType() { }

	public override object FindId(string name) { }

	public override bool get_PreserveWhitespace() { }

	public override void Validate() { }

}

