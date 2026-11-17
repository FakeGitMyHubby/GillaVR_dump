namespace UnityEngine;

internal class ScriptingUtility
{
	private class ListPrivateFieldAccess`1
	{
		internal T[] _items; //Field offset: 0x0
		internal int _size; //Field offset: 0x0
		internal int _version; //Field offset: 0x0

	}

	private struct TestClass
	{
		public int value; //Field offset: 0x0

	}


	[RequiredByNativeCode]
	private static void GetValueAtOffsetObjectInstanceID(nint handle, int offset, out EntityId instanceID) { }

	[RequiredByNativeCode]
	private static bool IsManagedCodeWorking() { }

}

