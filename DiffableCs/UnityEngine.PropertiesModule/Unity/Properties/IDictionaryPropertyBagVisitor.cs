namespace Unity.Properties;

public interface IDictionaryPropertyBagVisitor
{

	public void Visit(IDictionaryPropertyBag<TSet, TValue, TDictionary> properties, ref TSet container) { }

}

