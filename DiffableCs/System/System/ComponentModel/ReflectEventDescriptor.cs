namespace System.ComponentModel;

internal sealed class ReflectEventDescriptor : EventDescriptor
{
	private Type _type; //Field offset: 0x60
	private readonly Type _componentClass; //Field offset: 0x68
	private MethodInfo _addMethod; //Field offset: 0x70
	private MethodInfo _removeMethod; //Field offset: 0x78
	private EventInfo _realEvent; //Field offset: 0x80
	private bool _filledMethods; //Field offset: 0x88

	public override Type ComponentType
	{
		 get { } //Length: 8
	}

	public override Type EventType
	{
		 get { } //Length: 24
	}

	public override bool IsMulticast
	{
		 get { } //Length: 156
	}

	public ReflectEventDescriptor(Type componentClass, string name, Type type, Attribute[] attributes) { }

	public ReflectEventDescriptor(Type componentClass, EventInfo eventInfo) { }

	public ReflectEventDescriptor(Type componentType, EventDescriptor oldReflectEventDescriptor, Attribute[] attributes) { }

	public override void AddEventHandler(object component, Delegate value) { }

	protected override void FillAttributes(IList attributes) { }

	private void FillEventInfoAttribute(EventInfo realEventInfo, IList attributes) { }

	private void FillMethods() { }

	private void FillSingleMethodAttribute(MethodInfo realMethodInfo, IList attributes) { }

	public override Type get_ComponentType() { }

	public override Type get_EventType() { }

	public override bool get_IsMulticast() { }

	public override void RemoveEventHandler(object component, Delegate value) { }

}

