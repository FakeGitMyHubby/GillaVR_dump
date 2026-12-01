namespace Fusion;

public class SerializeReferenceTypePickerAttribute : DecoratingPropertyAttribute
{
	public bool GroupTypesByNamespace; //Field offset: 0x16
	public bool ShowFullName; //Field offset: 0x17
	private Type[] <Types>k__BackingField; //Field offset: 0x18

	public Type[] Types
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public SerializeReferenceTypePickerAttribute(Type[] types) { }

	public Type[] get_Types() { }

	private void set_Types(Type[] value) { }

}

