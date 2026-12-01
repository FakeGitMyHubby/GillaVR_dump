namespace Newtonsoft.Json.Converters;

internal class XProcessingInstructionWrapper : XObjectWrapper
{

	public override string LocalName
	{
		 get { } //Length: 28
	}

	private XProcessingInstruction ProcessingInstruction
	{
		 get { } //Length: 120
	}

	public override string Value
	{
		 get { } //Length: 28
		 set { } //Length: 60
	}

	public XProcessingInstructionWrapper(XProcessingInstruction processingInstruction) { }

	public override string get_LocalName() { }

	private XProcessingInstruction get_ProcessingInstruction() { }

	public override string get_Value() { }

	public override void set_Value(string value) { }

}

