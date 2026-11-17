namespace Mono.Globalization.Unicode;

internal class CodePointIndexer
{
	private class AttrListImpl : T
	{
		private List<string> attrNames; //Field offset: 0x10
		private List<string> attrValues; //Field offset: 0x18

		public int Length
		{
			 get { } //Length: 72
		}

		public string[] Names
		{
			 get { } //Length: 80
		}

		public string[] Values
		{
			 get { } //Length: 80
		}

		public AttrListImpl() { }

		internal void Add(string name, string value) { }

		internal void Clear() { }

		public int get_Length() { }

		public string[] get_Names() { }

		public string[] get_Values() { }

		public string GetName(int i) { }

		public string GetValue(int i) { }

		public string GetValue(string name) { }

	}

	private readonly TableRange[] ranges; //Field offset: 0x10
	public readonly int TotalCount; //Field offset: 0x18
	private int defaultIndex; //Field offset: 0x1C
	private int defaultCP; //Field offset: 0x20

	public CodePointIndexer(int[] starts, int[] ends, int defaultIndex, int defaultCP) { }

	public int ToIndex(int cp) { }

}

