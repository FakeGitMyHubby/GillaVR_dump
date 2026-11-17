namespace Unity.Properties;

public interface IIndexedProperties`1
{

	public bool TryGetProperty(ref TContainer container, int index, out IProperty<TContainer> property) { }

}

