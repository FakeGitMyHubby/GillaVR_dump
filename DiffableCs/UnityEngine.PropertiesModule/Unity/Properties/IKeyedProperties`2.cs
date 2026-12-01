namespace Unity.Properties;

public interface IKeyedProperties`2
{

	public bool TryGetProperty(ref TContainer container, TContainer key, out IProperty<TContainer> property) { }

}

