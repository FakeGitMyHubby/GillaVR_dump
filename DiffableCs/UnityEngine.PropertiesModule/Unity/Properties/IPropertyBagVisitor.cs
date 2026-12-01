namespace Unity.Properties;

public interface IPropertyBagVisitor
{

	public void Visit(IPropertyBag<TList> properties, ref TList container) { }

}

