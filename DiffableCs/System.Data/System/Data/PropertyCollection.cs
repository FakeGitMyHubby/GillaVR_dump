namespace System.Data;

public class PropertyCollection : Hashtable, LifecycleScopeWithContext<TScope>
{

	public PropertyCollection() { }

	protected PropertyCollection(SerializationInfo info, StreamingContext context) { }

	public override object Clone() { }

}

