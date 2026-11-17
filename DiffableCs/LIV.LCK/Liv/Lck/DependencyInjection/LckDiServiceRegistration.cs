namespace Liv.Lck.DependencyInjection;

public class LckDiServiceRegistration
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0`1
	{
		public Func<LckServiceProvider, TService> factory; //Field offset: 0x0

		public <>c__DisplayClass4_0`1() { }

		internal object <AddSingletonFactory>b__0(LckServiceProvider p) { }

	}

	[CompilerGenerated]
	private readonly Type <ServiceType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ServiceLifetime <Lifetime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Type <ImplementationType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private object <Instance>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<LckServiceProvider, object> <Factory>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Type <ForwardToServiceType>k__BackingField; //Field offset: 0x38

	public Func<LckServiceProvider, object> Factory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Type ForwardToServiceType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Type ImplementationType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public object Instance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ServiceLifetime Lifetime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Type ServiceType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LckDiServiceRegistration(Type serviceType, ServiceLifetime lifetime, Type implementationType) { }

	public LckDiServiceRegistration(Type serviceType, object instance) { }

	public LckDiServiceRegistration(Type serviceType, ServiceLifetime lifetime, Func<LckServiceProvider, object> factory) { }

	public LckDiServiceRegistration(Type serviceType, Type forwardToServiceType) { }

	[CompilerGenerated]
	public Func<LckServiceProvider, object> get_Factory() { }

	[CompilerGenerated]
	public Type get_ForwardToServiceType() { }

	[CompilerGenerated]
	public Type get_ImplementationType() { }

	[CompilerGenerated]
	public object get_Instance() { }

	[CompilerGenerated]
	public ServiceLifetime get_Lifetime() { }

	[CompilerGenerated]
	public Type get_ServiceType() { }

	[CompilerGenerated]
	private void set_Instance(object value) { }

	public void SetInstance(object instance) { }

}

