namespace System;

internal class TypeNames
{
	private sealed class LowLevelStack
	{
		private FormatParam[] _arr; //Field offset: 0x10
		private int _count; //Field offset: 0x18

		public LowLevelStack() { }

		public void Clear() { }

		public FormatParam Pop() { }

		public void Push(FormatParam item) { }

	}


}

