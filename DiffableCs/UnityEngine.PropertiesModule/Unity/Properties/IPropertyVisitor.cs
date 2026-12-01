namespace Unity.Properties;

public interface IPropertyVisitor
{

	public void Visit(Property<TKey, TValue> property, ref TKey container) { }

}

