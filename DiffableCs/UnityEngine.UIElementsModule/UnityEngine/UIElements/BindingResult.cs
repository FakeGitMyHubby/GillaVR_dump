namespace UnityEngine.UIElements;

public struct BindingResult
{
	private readonly BindingStatus <status>k__BackingField; //Field offset: 0x0
	private readonly string <message>k__BackingField; //Field offset: 0x8

	public string message
	{
		 get { } //Length: 8
	}

	public BindingStatus status
	{
		 get { } //Length: 8
	}

	public BindingResult(BindingStatus status, string message = null) { }

	public string get_message() { }

	public BindingStatus get_status() { }

}

