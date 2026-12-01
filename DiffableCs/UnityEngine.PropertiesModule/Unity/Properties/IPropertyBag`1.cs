namespace Unity.Properties;

public interface IPropertyBag`1 : T
{

	public void Accept(IPropertyBagVisitor visitor, ref TContainer container) { }

	public PropertyCollection<TContainer> GetProperties(ref TContainer container) { }

	public PropertyCollection<TContainer> GetProperties() { }

}

