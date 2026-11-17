namespace System.Data;

internal sealed class DataTablePropertyDescriptor : PropertyDescriptor
{
	[CompilerGenerated]
	private readonly DataTable <Table>k__BackingField; //Field offset: 0x88

	public override Type ComponentType
	{
		 get { } //Length: 96
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public override Type PropertyType
	{
		 get { } //Length: 96
	}

	public DataTable Table
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal DataTablePropertyDescriptor(DataTable dataTable) { }

	public override bool CanResetValue(object component) { }

	public override bool Equals(object other) { }

	public override Type get_ComponentType() { }

	public override bool get_IsReadOnly() { }

	public override Type get_PropertyType() { }

	[CompilerGenerated]
	public DataTable get_Table() { }

	public override int GetHashCode() { }

	public override object GetValue(object component) { }

	public override void ResetValue(object component) { }

	public override void SetValue(object component, object value) { }

	public override bool ShouldSerializeValue(object component) { }

}

