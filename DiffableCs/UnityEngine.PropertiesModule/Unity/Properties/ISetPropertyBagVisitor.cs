namespace Unity.Properties;

public interface ISetPropertyBagVisitor
{

	public void Visit(ISetPropertyBag<TList, TElement> properties, ref TList container) { }

}

