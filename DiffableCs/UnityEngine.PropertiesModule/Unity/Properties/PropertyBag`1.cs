namespace Unity.Properties;

public abstract class PropertyBag`1 : T, IEqualityComparer<NetworkObjectTypeId>, T, IEqualityComparer<PluginContractKey>, T
{
	[CompilerGenerated]
	private readonly InstantiationKind <InstantiationKind>k__BackingField; //Field offset: 0x0

	protected virtual InstantiationKind InstantiationKind
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private InstantiationKind Unity.Properties.IConstructor.InstantiationKind
	{
		 get { } //Length: 16
	}

	private static PropertyBag`1() { }

	protected PropertyBag`1() { }

	public void Accept(ITypeVisitor visitor) { }

	[CompilerGenerated]
	protected virtual InstantiationKind get_InstantiationKind() { }

	public abstract PropertyCollection<TContainer> GetProperties() { }

	public abstract PropertyCollection<TContainer> GetProperties(ref TContainer container) { }

	protected virtual TContainer Instantiate() { }

	private InstantiationKind Unity.Properties.IConstructor.get_InstantiationKind() { }

	private TContainer Unity.Properties.IConstructor<TContainer>.Instantiate() { }

	private void Unity.Properties.Internal.IPropertyBagRegister.Register() { }

	private void Unity.Properties.IPropertyBag.Accept(IPropertyBagVisitor visitor, ref object container) { }

	private void Unity.Properties.IPropertyBag<TContainer>.Accept(IPropertyBagVisitor visitor, ref TContainer container) { }

	private PropertyCollection<TContainer> Unity.Properties.IPropertyBag<TContainer>.GetProperties() { }

	private PropertyCollection<TContainer> Unity.Properties.IPropertyBag<TContainer>.GetProperties(ref TContainer container) { }

}

