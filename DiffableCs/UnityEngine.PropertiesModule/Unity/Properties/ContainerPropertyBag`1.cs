namespace Unity.Properties;

public abstract class ContainerPropertyBag`1 : T
{
	private readonly List<IProperty<TContainer>> m_PropertiesList; //Field offset: 0x0
	private readonly Dictionary<string, IProperty<TContainer>> m_PropertiesHash; //Field offset: 0x0

	private static ContainerPropertyBag`1() { }

	protected ContainerPropertyBag`1() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal ContainerPropertyBag`1(int initialCapacity) { }

	protected void AddProperty(Property<TContainer, TValue> property) { }

	public override PropertyCollection<TContainer> GetProperties() { }

	public override PropertyCollection<TContainer> GetProperties(ref TContainer container) { }

	public bool TryGetProperty(ref TContainer container, string name, out IProperty<TContainer> property) { }

}

