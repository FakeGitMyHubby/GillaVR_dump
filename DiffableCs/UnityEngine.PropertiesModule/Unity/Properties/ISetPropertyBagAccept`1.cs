namespace Unity.Properties;

public interface ISetPropertyBagAccept`1
{

	public void Accept(ISetPropertyBagVisitor visitor, ref TContainer container) { }

}

