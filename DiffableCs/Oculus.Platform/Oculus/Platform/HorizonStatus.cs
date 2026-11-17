namespace Oculus.Platform;

public class HorizonStatus
{
	private int code; //Field offset: 0x10
	private string context; //Field offset: 0x18

	public HorizonStatus(int code, string context) { }

	public int Code() { }

	public string GetContext() { }

	public bool IsSuccess() { }

	public void ThrowIfError() { }

}

