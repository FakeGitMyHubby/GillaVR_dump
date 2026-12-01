namespace System;

public sealed class Version : IComparable<FixedList512Bytes<T>>, T, IComparable<FixedList512Bytes<T>>, T, IComparable<FixedList512Bytes<T>>
{
	private readonly int _Major; //Field offset: 0x10
	private readonly int _Minor; //Field offset: 0x14
	private readonly int _Build; //Field offset: 0x18
	private readonly int _Revision; //Field offset: 0x1C

	public int Build
	{
		 get { } //Length: 8
	}

	private int DefaultFormatFieldCount
	{
		 get { } //Length: 40
	}

	public int Major
	{
		 get { } //Length: 8
	}

	public int Minor
	{
		 get { } //Length: 8
	}

	public int Revision
	{
		 get { } //Length: 8
	}

	public Version(int major, int minor, int build, int revision) { }

	public Version(int major, int minor, int build) { }

	public Version(int major, int minor) { }

	public Version(string version) { }

	public Version() { }

	private Version(Version version) { }

	public object Clone() { }

	public int CompareTo(Version value) { }

	public int CompareTo(object version) { }

	public bool Equals(Version obj) { }

	public override bool Equals(object obj) { }

	public int get_Build() { }

	private int get_DefaultFormatFieldCount() { }

	public int get_Major() { }

	public int get_Minor() { }

	public int get_Revision() { }

	public override int GetHashCode() { }

	public static bool op_Equality(Version v1, Version v2) { }

	public static bool op_GreaterThan(Version v1, Version v2) { }

	public static bool op_GreaterThanOrEqual(Version v1, Version v2) { }

	public static bool op_Inequality(Version v1, Version v2) { }

	public static bool op_LessThan(Version v1, Version v2) { }

	public static bool op_LessThanOrEqual(Version v1, Version v2) { }

	public static Version Parse(string input) { }

	private static Version ParseVersion(ReadOnlySpan<char> input, bool throwOnFailure) { }

	private bool System.ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	private StringBuilder ToCachedStringBuilder(int fieldCount) { }

	public string ToString(int fieldCount) { }

	public override string ToString() { }

	public bool TryFormat(Span<char> destination, out int charsWritten) { }

	public bool TryFormat(Span<char> destination, int fieldCount, out int charsWritten) { }

	public static bool TryParse(string input, out Version result) { }

	private static bool TryParseComponent(ReadOnlySpan<char> component, string componentName, bool throwOnFailure, out int parsedComponent) { }

}

