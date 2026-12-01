namespace Unity.Properties;

public abstract class ContainerPropertyBag`1 : PlayFabRequestEvent<DeleteStatisticsRequest>
{
	private readonly List<IProperty<TElement>> m_PropertiesList; //Field offset: 0x0
	private readonly Dictionary<string, IProperty<TElement>> m_PropertiesHash; //Field offset: 0x0

	private static ContainerPropertyBag`1() { }

	protected ContainerPropertyBag`1() { }

	internal ContainerPropertyBag`1(int initialCapacity) { }

	protected void AddProperty(Property<TElement, TValue> property) { }

	public override PropertyCollection<TElement> GetProperties() { }

	public override PropertyCollection<TElement> GetProperties(ref TElement container) { }

	public bool TryGetProperty(ref TElement container, string name, out IProperty<TElement> property) { }

}

