namespace Liv.Lck.DependencyInjection;

public class LckDiServiceRegistration
{
	private sealed class <>c__DisplayClass4_0`1
	{
		public Func<LckServiceProvider, TForwardTo> factory; //Field offset: 0x0

		public <>c__DisplayClass4_0`1() { }

		internal object <AddSingletonFactory>b__0(LckServiceProvider p) { }

	}

	private readonly Type <ServiceType>k__BackingField; //Field offset: 0x10
	private readonly ServiceLifetime <Lifetime>k__BackingField; //Field offset: 0x18
	private readonly Type <ImplementationType>k__BackingField; //Field offset: 0x20
	private object <Instance>k__BackingField; //Field offset: 0x28
	private readonly Func<LckServiceProvider, object> <Factory>k__BackingField; //Field offset: 0x30
	private readonly Type <ForwardToServiceType>k__BackingField; //Field offset: 0x38

	public Func<LckServiceProvider, object> Factory
	{
		 get { } //Length: 8
	}

	public Type ForwardToServiceType
	{
		 get { } //Length: 8
	}

	public Type ImplementationType
	{
		 get { } //Length: 8
	}

	public object Instance
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public ServiceLifetime Lifetime
	{
		 get { } //Length: 8
	}

	public Type ServiceType
	{
		 get { } //Length: 8
	}

	public LckDiServiceRegistration(Type serviceType, ServiceLifetime lifetime, Type implementationType) { }

	public LckDiServiceRegistration(Type serviceType, object instance) { }

	public LckDiServiceRegistration(Type serviceType, ServiceLifetime lifetime, Func<LckServiceProvider, object> factory) { }

	public LckDiServiceRegistration(Type serviceType, Type forwardToServiceType) { }

	public Func<LckServiceProvider, object> get_Factory() { }

	public Type get_ForwardToServiceType() { }

	public Type get_ImplementationType() { }

	public object get_Instance() { }

	public ServiceLifetime get_Lifetime() { }

	public Type get_ServiceType() { }

	private void set_Instance(object value) { }

	public void SetInstance(object instance) { }

}

