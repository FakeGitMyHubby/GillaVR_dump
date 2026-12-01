namespace System.Configuration;

public class DictionarySectionHandler : IEquatable<T>
{

	protected virtual string KeyAttributeName
	{
		 get { } //Length: 56
	}

	protected virtual string ValueAttributeName
	{
		 get { } //Length: 56
	}

	public DictionarySectionHandler() { }

	public virtual object Create(object parent, object context, XmlNode section) { }

	protected virtual string get_KeyAttributeName() { }

	protected virtual string get_ValueAttributeName() { }

}

