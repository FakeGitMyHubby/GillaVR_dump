namespace System;

internal static class ParameterizedStrings
{
	private class AttributeInfo
	{
		private AttributeUsageAttribute _usage; //Field offset: 0x10
		private int _inheritanceLevel; //Field offset: 0x18

		public int InheritanceLevel
		{
			 get { } //Length: 8
		}

		public AttributeUsageAttribute Usage
		{
			 get { } //Length: 8
		}

		public AttributeInfo(AttributeUsageAttribute usage, int inheritanceLevel) { }

		public int get_InheritanceLevel() { }

		public AttributeUsageAttribute get_Usage() { }

	}

	public struct FormatParam
	{
		private readonly int _int32; //Field offset: 0x0
		private readonly string _string; //Field offset: 0x8

		public int Int32
		{
			 get { } //Length: 8
		}

		public object Object
		{
			 get { } //Length: 56
		}

		public string String
		{
			 get { } //Length: 36
		}

		public FormatParam(int value) { }

		private FormatParam(int intValue, string stringValue) { }

		public int get_Int32() { }

		public object get_Object() { }

		public string get_String() { }

		public static FormatParam op_Implicit(int value) { }

	}

	[ThreadStatic]
	private static LowLevelStack _cachedStack; //Field offset: 0x80000000

	private static bool AsBool(int i) { }

	private static int AsInt(bool b) { }

	public static string Evaluate(string format, FormatParam[] args) { }

	private static string EvaluateInternal(string format, ref int pos, FormatParam[] args, LowLevelStack stack, ref FormatParam[] dynamicVars, ref FormatParam[] staticVars) { }

	private static string FormatPrintF(string format, object arg) { }

	private static FormatParam[] GetDynamicOrStaticVariables(char c, ref FormatParam[] dynamicVars, ref FormatParam[] staticVars, out int index) { }

	private static int snprintf(byte* str, nint size, string format, string arg1) { }

	private static int snprintf(byte* str, nint size, string format, int arg1) { }

	private static string StringFromAsciiBytes(byte[] buffer, int offset, int length) { }

}

