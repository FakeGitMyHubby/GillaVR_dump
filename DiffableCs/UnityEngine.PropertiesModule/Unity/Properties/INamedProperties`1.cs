namespace Unity.Properties;

public interface INamedProperties`1
{

	public bool TryGetProperty(ref TElement container, string name, out IProperty<TElement> property) { }

}

