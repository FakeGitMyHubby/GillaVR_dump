namespace System.ComponentModel;

public sealed class DataObjectAttribute : Attribute
{
	public static readonly DataObjectAttribute DataObject; //Field offset: 0x0
	public static readonly DataObjectAttribute NonDataObject; //Field offset: 0x8
	public static readonly DataObjectAttribute Default; //Field offset: 0x10
	private readonly bool <IsDataObject>k__BackingField; //Field offset: 0x10

	public bool IsDataObject
	{
		 get { } //Length: 8
	}

	private static DataObjectAttribute() { }

	public DataObjectAttribute() { }

	public DataObjectAttribute(bool isDataObject) { }

	public override bool Equals(object obj) { }

	public bool get_IsDataObject() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

