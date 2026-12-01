namespace Unity.Properties;

public interface IListPropertyBagVisitor
{

	public void Visit(IListPropertyBag<TCollection, TElement> properties, ref TCollection container) { }

}

