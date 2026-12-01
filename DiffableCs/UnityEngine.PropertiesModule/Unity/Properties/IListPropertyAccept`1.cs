namespace Unity.Properties;

public interface IListPropertyAccept`1
{

	public void Accept(IListPropertyVisitor visitor, Property<TContainer, TContainer> property, ref TContainer container, ref TContainer list) { }

}

