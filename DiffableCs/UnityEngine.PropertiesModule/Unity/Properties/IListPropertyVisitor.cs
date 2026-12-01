namespace Unity.Properties;

public interface IListPropertyVisitor
{

	public void Visit(Property<TContainer, TValue> property, ref TContainer container, ref TValue list) { }

}

