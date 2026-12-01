namespace Fusion;

public abstract class FusionGlobalScriptableObjectSourceAttribute : Attribute
{
	private readonly Type <ObjectType>k__BackingField; //Field offset: 0x10
	private int <Order>k__BackingField; //Field offset: 0x18
	private bool <AllowEditMode>k__BackingField; //Field offset: 0x1C
	private bool <AllowFallback>k__BackingField; //Field offset: 0x1D

	public bool AllowEditMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool AllowFallback
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Type ObjectType
	{
		 get { } //Length: 8
	}

	public int Order
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FusionGlobalScriptableObjectSourceAttribute(Type objectType) { }

	public bool get_AllowEditMode() { }

	public bool get_AllowFallback() { }

	public Type get_ObjectType() { }

	public int get_Order() { }

	public abstract FusionGlobalScriptableObjectLoadResult Load(Type type) { }

	public virtual Task<FusionGlobalScriptableObjectLoadResult> LoadAsync(Type type) { }

	public void set_AllowEditMode(bool value) { }

	public void set_AllowFallback(bool value) { }

	public void set_Order(int value) { }

}

