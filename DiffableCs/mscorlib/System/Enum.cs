namespace System;

[ComVisible(True)]
public abstract class Enum : T, T, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Type> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <SelectProperty>b__2_0(Type t) { }

	}

	private struct EnumResult
	{
		internal object parsedEnum; //Field offset: 0x0
		internal bool canThrow; //Field offset: 0x8
		internal ParseFailureKind m_failure; //Field offset: 0xC
		internal string m_failureMessageID; //Field offset: 0x10
		internal string m_failureParameter; //Field offset: 0x18
		internal object m_failureMessageFormatArgument; //Field offset: 0x20
		internal Exception m_innerException; //Field offset: 0x28

		internal Exception GetEnumParseException() { }

		internal void Init(bool canMethodThrow) { }

		internal void SetFailure(Exception unhandledException) { }

		internal void SetFailure(ParseFailureKind failure, string failureParameter) { }

		internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument) { }

	}

	private enum ParseFailureKind : int
	{
		None = null,
		Argument = null,
		ArgumentNull = null,
		ArgumentWithParameter = null,
		UnhandledException = null,
	}

	private static readonly char[] enumSeperatorCharArray; //Field offset: 0x0
	private const string enumSeperator = null; //Field offset: 0x0

	private static Enum() { }

	protected Enum() { }

	public int CompareTo(object target) { }

	public override bool Equals(object obj) { }

	[ComVisible(True)]
	public static string Format(Type enumType, object value, string format) { }

	private int get_hashcode() { }

	private object get_value() { }

	private static ValuesAndNames GetCachedValuesAndNames(RuntimeType enumType, bool getNames) { }

	private static bool GetEnumValuesAndNames(RuntimeType enumType, out ulong[] values, out string[] names) { }

	public override int GetHashCode() { }

	[ComVisible(True)]
	public static string GetName(Type enumType, object value) { }

	[ComVisible(True)]
	public static string[] GetNames(Type enumType) { }

	public TypeCode GetTypeCode() { }

	[ComVisible(True)]
	public static Type GetUnderlyingType(Type enumType) { }

	internal object GetValue() { }

	[ComVisible(True)]
	public static Array GetValues(Type enumType) { }

	public bool HasFlag(Enum flag) { }

	private static object InternalBoxEnum(RuntimeType enumType, long value) { }

	private static int InternalCompareTo(object o1, object o2) { }

	private static string InternalFlagsFormat(RuntimeType eT, object value) { }

	private static string InternalFormat(RuntimeType eT, object value) { }

	private static string InternalFormattedHexString(object value) { }

	internal static string[] InternalGetNames(RuntimeType enumType) { }

	internal static RuntimeType InternalGetUnderlyingType(RuntimeType enumType) { }

	internal static ulong[] InternalGetValues(RuntimeType enumType) { }

	private bool InternalHasFlag(Enum flags) { }

	[ComVisible(True)]
	public static bool IsDefined(Type enumType, object value) { }

	[ComVisible(True)]
	public static object Parse(Type enumType, string value) { }

	[ComVisible(True)]
	public static object Parse(Type enumType, string value, bool ignoreCase) { }

	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	private decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[ComVisible(True)]
	public static object ToObject(Type enumType, short value) { }

	[CLSCompliant(False)]
	[ComVisible(True)]
	public static object ToObject(Type enumType, sbyte value) { }

	private static object ToObject(Type enumType, bool value) { }

	[ComVisible(True)]
	public static object ToObject(Type enumType, object value) { }

	[ComVisible(True)]
	public static object ToObject(Type enumType, long value) { }

	[CLSCompliant(False)]
	[ComVisible(True)]
	public static object ToObject(Type enumType, uint value) { }

	[ComVisible(True)]
	public static object ToObject(Type enumType, int value) { }

	private static object ToObject(Type enumType, char value) { }

	[CLSCompliant(False)]
	[ComVisible(True)]
	public static object ToObject(Type enumType, ulong value) { }

	[CLSCompliant(False)]
	[ComVisible(True)]
	public static object ToObject(Type enumType, ushort value) { }

	[ComVisible(True)]
	public static object ToObject(Type enumType, byte value) { }

	[Obsolete("The provider argument is not used. Please use ToString(String).")]
	public string ToString(string format, IFormatProvider provider) { }

	[Obsolete("The provider argument is not used. Please use ToString().")]
	public string ToString(IFormatProvider provider) { }

	public override string ToString() { }

	public string ToString(string format) { }

	internal static ulong ToUInt64(object value) { }

	public static bool TryParse(string value, out TEnum result) { }

	public static bool TryParse(string value, bool ignoreCase, out TEnum result) { }

	public static bool TryParse(Type enumType, string value, bool ignoreCase, out object result) { }

	public static bool TryParse(Type enumType, string value, out object result) { }

	private static bool TryParseEnum(Type enumType, string value, bool ignoreCase, ref EnumResult parseResult) { }

}

