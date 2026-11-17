namespace Unity.Properties;

[IsReadOnly]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct ConversionRegistry : IEquatable<T>
{
	private readonly Dictionary<ConverterKey, Delegate> m_Converters; //Field offset: 0x0
	private readonly Dictionary<ConverterKey, Func<Delegate>> m_LazyConverters; //Field offset: 0x8

	private ConversionRegistry(Dictionary<ConverterKey, Delegate> storage) { }

	public void Apply(ConversionRegistry registry) { }

	public static ConversionRegistry Create() { }

	public bool Equals(ConversionRegistry x, ConversionRegistry y) { }

	public Delegate GetConverter(Type source, Type destination) { }

	public int GetHashCode(ConversionRegistry obj) { }

	public void LazyRegister(Type source, Type destination, Func<Delegate> converter) { }

	public void Register(Type source, Type destination, Delegate converter) { }

	public bool TryGetConverter(Type source, Type destination, out Delegate converter) { }

}

