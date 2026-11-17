namespace System.Diagnostics;

[AttributeUsage(3, AllowMultiple = False)]
[ComVisible(True)]
public sealed class DebuggableAttribute : Attribute
{
	private delegate OnCultureInfoChangedDelegate
	{

		public OnCultureInfoChangedDelegate(object object, nint method) { }

		public virtual void Invoke(string language) { }

	}

	private DebuggingModes m_debuggingModes; //Field offset: 0x10

	public DebuggableAttribute(DebuggingModes modes) { }

}

