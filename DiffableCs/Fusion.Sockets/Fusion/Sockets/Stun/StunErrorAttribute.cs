namespace Fusion.Sockets.Stun;

internal class StunErrorAttribute
{
	private int <Code>k__BackingField; //Field offset: 0x10
	private string <ReasonText>k__BackingField; //Field offset: 0x18

	public int Code
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string ReasonText
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public StunErrorAttribute(int code, string reasonText) { }

	public int get_Code() { }

	public string get_ReasonText() { }

	public void set_Code(int value) { }

	public void set_ReasonText(string value) { }

}

