namespace System.Dynamic;

public abstract class ConvertBinder : DynamicMetaObjectBinder
{
	private readonly Type <Type>k__BackingField; //Field offset: 0x18

	public Type Type
	{
		 get { } //Length: 8
	}

	public sealed override DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	public DynamicMetaObject FallbackConvert(DynamicMetaObject target) { }

	public abstract DynamicMetaObject FallbackConvert(DynamicMetaObject target, DynamicMetaObject errorSuggestion) { }

	public Type get_Type() { }

}

