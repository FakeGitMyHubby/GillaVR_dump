namespace System.Data;

internal sealed class DataError
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DataColumn, Type> <>9__10_0; //Field offset: 0x8
		public static Func<DataTable, IEnumerable<Type>> <>9__11_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Type <GetPreviouslyDeclaredDataTypes>b__10_0(DataColumn column) { }

		internal IEnumerable<Type> <GetPreviouslyDeclaredDataTypes>b__11_0(DataTable table) { }

	}

	private string _rowError; //Field offset: 0x10
	private int _count; //Field offset: 0x18
	private ColumnError[] _errorList; //Field offset: 0x20

	internal bool HasErrors
	{
		 get { } //Length: 48
	}

	internal string Text
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	internal DataError() { }

	internal DataError(string rowError) { }

	internal void Clear(DataColumn column) { }

	internal void Clear() { }

	internal bool get_HasErrors() { }

	internal string get_Text() { }

	internal string GetColumnError(DataColumn column) { }

	internal DataColumn[] GetColumnsInError() { }

	internal int IndexOf(DataColumn column) { }

	internal void set_Text(string value) { }

	internal void SetColumnError(DataColumn column, string error) { }

	private void SetText(string errorText) { }

}

