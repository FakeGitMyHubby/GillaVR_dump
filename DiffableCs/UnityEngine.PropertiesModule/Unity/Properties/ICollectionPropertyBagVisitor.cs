namespace Unity.Properties;

public interface ICollectionPropertyBagVisitor
{

	public void Visit(ICollectionPropertyBag<TContainer, TContainer> properties, ref TContainer container) { }

}

