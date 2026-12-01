namespace Newtonsoft.Json.Serialization;

public class ErrorEventArgs : EventArgs
{
	private readonly object <CurrentObject>k__BackingField; //Field offset: 0x10
	private readonly ErrorContext <ErrorContext>k__BackingField; //Field offset: 0x18

	public object CurrentObject
	{
		 get { } //Length: 8
	}

	public ErrorContext ErrorContext
	{
		 get { } //Length: 8
	}

	public ErrorEventArgs(object currentObject, ErrorContext errorContext) { }

	public object get_CurrentObject() { }

	public ErrorContext get_ErrorContext() { }

}

