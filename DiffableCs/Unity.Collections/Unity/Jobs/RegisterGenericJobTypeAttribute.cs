namespace Unity.Jobs;

public class RegisterGenericJobTypeAttribute : Attribute
{
	public Type ConcreteType; //Field offset: 0x10

	public RegisterGenericJobTypeAttribute(Type type) { }

}

