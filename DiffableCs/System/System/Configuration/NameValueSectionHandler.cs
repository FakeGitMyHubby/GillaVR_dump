namespace System.Configuration;

public class NameValueSectionHandler : IEquatable<T>
{

	protected virtual string KeyAttributeName
	{
		 get { } //Length: 56
	}

	protected virtual string ValueAttributeName
	{
		 get { } //Length: 56
	}

	public NameValueSectionHandler() { }

	public object Create(object parent, object context, XmlNode section) { }

	protected virtual string get_KeyAttributeName() { }

	protected virtual string get_ValueAttributeName() { }

}

