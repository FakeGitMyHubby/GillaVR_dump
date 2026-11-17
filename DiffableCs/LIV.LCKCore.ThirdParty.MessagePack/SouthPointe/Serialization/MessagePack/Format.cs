namespace SouthPointe.Serialization.MessagePack;

public struct Format
{
	public const byte UInt8 = null; //Field offset: 0x0
	public const byte UInt32 = null; //Field offset: 0x0
	public const byte UInt64 = null; //Field offset: 0x0
	public const byte Int8 = null; //Field offset: 0x0
	public const byte Int16 = null; //Field offset: 0x0
	public const byte Int32 = null; //Field offset: 0x0
	public const byte Int64 = null; //Field offset: 0x0
	public const byte FixExt1 = null; //Field offset: 0x0
	public const byte FixExt2 = null; //Field offset: 0x0
	public const byte UInt16 = null; //Field offset: 0x0
	public const byte FixExt4 = null; //Field offset: 0x0
	public const byte FixExt16 = null; //Field offset: 0x0
	public const byte Str8 = null; //Field offset: 0x0
	public const byte Str16 = null; //Field offset: 0x0
	public const byte Str32 = null; //Field offset: 0x0
	public const byte Array16 = null; //Field offset: 0x0
	public const byte Array32 = null; //Field offset: 0x0
	public const byte Map16 = null; //Field offset: 0x0
	public const byte Map32 = null; //Field offset: 0x0
	public const byte FixExt8 = null; //Field offset: 0x0
	public const byte NegativeFixIntMin = null; //Field offset: 0x0
	public const byte NegativeFixIntMax = null; //Field offset: 0x0
	public const byte Float32 = null; //Field offset: 0x0
	public const byte PositiveFixIntMin = null; //Field offset: 0x0
	public const byte PositiveFixIntMax = null; //Field offset: 0x0
	public const byte FixMapMin = null; //Field offset: 0x0
	public const byte FixMapMax = null; //Field offset: 0x0
	public const byte FixArrayMin = null; //Field offset: 0x0
	public const byte FixArrayMax = null; //Field offset: 0x0
	public const byte FixStrMin = null; //Field offset: 0x0
	public const byte FixStrMax = null; //Field offset: 0x0
	public const byte Float64 = null; //Field offset: 0x0
	public const byte Nil = null; //Field offset: 0x0
	public const byte False = null; //Field offset: 0x0
	public const byte True = null; //Field offset: 0x0
	public const byte Bin8 = null; //Field offset: 0x0
	public const byte Bin16 = null; //Field offset: 0x0
	public const byte Bin32 = null; //Field offset: 0x0
	public const byte Ext8 = null; //Field offset: 0x0
	public const byte Ext16 = null; //Field offset: 0x0
	public const byte Ext32 = null; //Field offset: 0x0
	public const byte NeverUsed = null; //Field offset: 0x0
	public readonly byte Value; //Field offset: 0x0

	public bool IsArray16
	{
		 get { } //Length: 16
	}

	public bool IsArray32
	{
		 get { } //Length: 16
	}

	public bool IsArrayFamily
	{
		 get { } //Length: 32
	}

	public bool IsBin16
	{
		 get { } //Length: 16
	}

	public bool IsBin32
	{
		 get { } //Length: 16
	}

	public bool IsBin8
	{
		 get { } //Length: 16
	}

	public bool IsBinaryFamily
	{
		 get { } //Length: 24
	}

	public bool IsBoolFamily
	{
		 get { } //Length: 20
	}

	public bool IsEmptyArray
	{
		 get { } //Length: 16
	}

	public bool IsExt16
	{
		 get { } //Length: 16
	}

	public bool IsExt32
	{
		 get { } //Length: 16
	}

	public bool IsExt8
	{
		 get { } //Length: 16
	}

	public bool IsExtFamily
	{
		 get { } //Length: 40
	}

	public bool IsFalse
	{
		 get { } //Length: 16
	}

	public bool IsFixArray
	{
		 get { } //Length: 20
	}

	public bool IsFixExt1
	{
		 get { } //Length: 16
	}

	public bool IsFixExt16
	{
		 get { } //Length: 16
	}

	public bool IsFixExt2
	{
		 get { } //Length: 16
	}

	public bool IsFixExt4
	{
		 get { } //Length: 16
	}

	public bool IsFixExt8
	{
		 get { } //Length: 16
	}

	public bool IsFixMap
	{
		 get { } //Length: 16
	}

	public bool IsFixStr
	{
		 get { } //Length: 20
	}

	public bool IsFloat32
	{
		 get { } //Length: 16
	}

	public bool IsFloat64
	{
		 get { } //Length: 16
	}

	public bool IsFloatFamily
	{
		 get { } //Length: 20
	}

	public bool IsInt16
	{
		 get { } //Length: 16
	}

	public bool IsInt32
	{
		 get { } //Length: 16
	}

	public bool IsInt64
	{
		 get { } //Length: 16
	}

	public bool IsInt8
	{
		 get { } //Length: 16
	}

	public bool IsIntFamily
	{
		 get { } //Length: 48
	}

	public bool IsMap16
	{
		 get { } //Length: 16
	}

	public bool IsMap32
	{
		 get { } //Length: 16
	}

	public bool IsMapFamily
	{
		 get { } //Length: 32
	}

	public bool IsNegativeFixInt
	{
		 get { } //Length: 16
	}

	public bool IsNeverUsed
	{
		 get { } //Length: 16
	}

	public bool IsNil
	{
		 get { } //Length: 16
	}

	public bool IsPositiveFixInt
	{
		 get { } //Length: 16
	}

	public bool IsStr16
	{
		 get { } //Length: 16
	}

	public bool IsStr32
	{
		 get { } //Length: 16
	}

	public bool IsStr8
	{
		 get { } //Length: 16
	}

	public bool IsStringFamily
	{
		 get { } //Length: 40
	}

	public bool IsTrue
	{
		 get { } //Length: 16
	}

	public bool IsUInt16
	{
		 get { } //Length: 16
	}

	public bool IsUInt32
	{
		 get { } //Length: 16
	}

	public bool IsUInt64
	{
		 get { } //Length: 16
	}

	public bool IsUInt8
	{
		 get { } //Length: 16
	}

	public Format(byte value) { }

	private bool Between(byte min, byte max) { }

	public override bool Equals(object obj) { }

	public bool get_IsArray16() { }

	public bool get_IsArray32() { }

	public bool get_IsArrayFamily() { }

	public bool get_IsBin16() { }

	public bool get_IsBin32() { }

	public bool get_IsBin8() { }

	public bool get_IsBinaryFamily() { }

	public bool get_IsBoolFamily() { }

	public bool get_IsEmptyArray() { }

	public bool get_IsExt16() { }

	public bool get_IsExt32() { }

	public bool get_IsExt8() { }

	public bool get_IsExtFamily() { }

	public bool get_IsFalse() { }

	public bool get_IsFixArray() { }

	public bool get_IsFixExt1() { }

	public bool get_IsFixExt16() { }

	public bool get_IsFixExt2() { }

	public bool get_IsFixExt4() { }

	public bool get_IsFixExt8() { }

	public bool get_IsFixMap() { }

	public bool get_IsFixStr() { }

	public bool get_IsFloat32() { }

	public bool get_IsFloat64() { }

	public bool get_IsFloatFamily() { }

	public bool get_IsInt16() { }

	public bool get_IsInt32() { }

	public bool get_IsInt64() { }

	public bool get_IsInt8() { }

	public bool get_IsIntFamily() { }

	public bool get_IsMap16() { }

	public bool get_IsMap32() { }

	public bool get_IsMapFamily() { }

	public bool get_IsNegativeFixInt() { }

	public bool get_IsNeverUsed() { }

	public bool get_IsNil() { }

	public bool get_IsPositiveFixInt() { }

	public bool get_IsStr16() { }

	public bool get_IsStr32() { }

	public bool get_IsStr8() { }

	public bool get_IsStringFamily() { }

	public bool get_IsTrue() { }

	public bool get_IsUInt16() { }

	public bool get_IsUInt32() { }

	public bool get_IsUInt64() { }

	public bool get_IsUInt8() { }

	public override int GetHashCode() { }

	public static byte op_BitwiseAnd(Format f1, byte value) { }

	public static bool op_Equality(Format f1, Format f2) { }

	public static bool op_Inequality(Format f1, Format f2) { }

	public override string ToString() { }

}

