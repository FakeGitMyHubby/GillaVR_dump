namespace Photon.Client;

[DefaultMember("Item")]
public class OperationResponse
{
	public byte OperationCode; //Field offset: 0x10
	public short ReturnCode; //Field offset: 0x12
	public string DebugMessage; //Field offset: 0x18
	public ParameterDictionary Parameters; //Field offset: 0x20

	public object Item
	{
		 get { } //Length: 40
		 set { } //Length: 24
	}

	public OperationResponse() { }

	public object get_Item(byte parameterCode) { }

	public void set_Item(byte parameterCode, object value) { }

	public override string ToString() { }

	public string ToStringFull() { }

}

