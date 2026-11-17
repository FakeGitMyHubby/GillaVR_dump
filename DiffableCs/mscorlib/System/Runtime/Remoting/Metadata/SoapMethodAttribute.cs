namespace System.Runtime.Remoting.Metadata;

[AttributeUsage(64)]
[ComVisible(True)]
public sealed class SoapMethodAttribute : SoapAttribute
{
	private string _responseElement; //Field offset: 0x28
	private string _responseNamespace; //Field offset: 0x30
	private string _returnElement; //Field offset: 0x38
	private string _soapAction; //Field offset: 0x40
	private bool _useAttribute; //Field offset: 0x48
	private string _namespace; //Field offset: 0x50

	public override bool UseAttribute
	{
		 get { } //Length: 8
	}

	public override string XmlNamespace
	{
		 get { } //Length: 8
	}

	public SoapMethodAttribute() { }

	public override bool get_UseAttribute() { }

	public override string get_XmlNamespace() { }

	internal override void SetReflectionObject(object reflectionObject) { }

}

