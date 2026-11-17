namespace Unity.Properties;

public interface IPropertyAccept`1
{

	public void Accept(IPropertyVisitor visitor, ref TContainer container) { }

}

