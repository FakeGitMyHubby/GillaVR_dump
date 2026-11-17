namespace System.Runtime.Remoting.Metadata;

[ComVisible(True)]
public class SoapAttribute : Attribute
{
	private bool _useAttribute; //Field offset: 0x10
	protected string ProtXmlNamespace; //Field offset: 0x18
	protected object ReflectInfo; //Field offset: 0x20

	public virtual bool UseAttribute
	{
		 get { } //Length: 8
	}

	public virtual string XmlNamespace
	{
		 get { } //Length: 8
	}

	public SoapAttribute() { }

	public virtual bool get_UseAttribute() { }

	public virtual string get_XmlNamespace() { }

	internal virtual void SetReflectionObject(object reflectionObject) { }

}

