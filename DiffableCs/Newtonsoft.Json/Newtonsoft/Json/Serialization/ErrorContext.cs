namespace Newtonsoft.Json.Serialization;

public class ErrorContext
{
	private bool <Traced>k__BackingField; //Field offset: 0x10
	private readonly Exception <Error>k__BackingField; //Field offset: 0x18
	private readonly object <OriginalObject>k__BackingField; //Field offset: 0x20
	private readonly object <Member>k__BackingField; //Field offset: 0x28
	private readonly string <Path>k__BackingField; //Field offset: 0x30
	private bool <Handled>k__BackingField; //Field offset: 0x38

	public Exception Error
	{
		 get { } //Length: 8
	}

	public bool Handled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public object Member
	{
		 get { } //Length: 8
	}

	public object OriginalObject
	{
		 get { } //Length: 8
	}

	public string Path
	{
		 get { } //Length: 8
	}

	internal bool Traced
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ErrorContext(object originalObject, object member, string path, Exception error) { }

	public Exception get_Error() { }

	public bool get_Handled() { }

	public object get_Member() { }

	public object get_OriginalObject() { }

	public string get_Path() { }

	internal bool get_Traced() { }

	public void set_Handled(bool value) { }

	internal void set_Traced(bool value) { }

}

