namespace Oculus.Platform.Models;

public class HttpTransferUpdate
{
	private byte[] <Payload>k__BackingField; //Field offset: 0x10
	private ulong <ID>k__BackingField; //Field offset: 0x18
	private bool <IsCompleted>k__BackingField; //Field offset: 0x20

	public ulong ID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsCompleted
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public byte[] Payload
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public HttpTransferUpdate() { }

	public ulong get_ID() { }

	public bool get_IsCompleted() { }

	public byte[] get_Payload() { }

	public void set_ID(ulong value) { }

	public void set_IsCompleted(bool value) { }

	public void set_Payload(byte[] value) { }

	public string ToJson() { }

}

