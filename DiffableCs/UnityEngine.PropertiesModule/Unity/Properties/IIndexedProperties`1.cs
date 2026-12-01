namespace Unity.Properties;

public interface IIndexedProperties`1
{

	public bool TryGetProperty(ref TValue container, int index, out IProperty<TValue> property) { }

}

