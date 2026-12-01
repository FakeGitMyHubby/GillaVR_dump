namespace System.ComponentModel;

public sealed class DataObjectFieldAttribute : Attribute
{
	private readonly bool <IsIdentity>k__BackingField; //Field offset: 0x10
	private readonly bool <IsNullable>k__BackingField; //Field offset: 0x11
	private readonly int <Length>k__BackingField; //Field offset: 0x14
	private readonly bool <PrimaryKey>k__BackingField; //Field offset: 0x18

	public bool IsIdentity
	{
		 get { } //Length: 8
	}

	public bool IsNullable
	{
		 get { } //Length: 8
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public bool PrimaryKey
	{
		 get { } //Length: 8
	}

	public DataObjectFieldAttribute(bool primaryKey) { }

	public DataObjectFieldAttribute(bool primaryKey, bool isIdentity) { }

	public DataObjectFieldAttribute(bool primaryKey, bool isIdentity, bool isNullable) { }

	public DataObjectFieldAttribute(bool primaryKey, bool isIdentity, bool isNullable, int length) { }

	public override bool Equals(object obj) { }

	public bool get_IsIdentity() { }

	public bool get_IsNullable() { }

	public int get_Length() { }

	public bool get_PrimaryKey() { }

	public override int GetHashCode() { }

}

