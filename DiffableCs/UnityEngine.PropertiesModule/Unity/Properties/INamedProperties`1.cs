namespace Unity.Properties;

public interface INamedProperties`1
{

	public bool TryGetProperty(ref TContainer container, string name, out IProperty<TContainer> property) { }

}

