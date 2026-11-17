namespace System.Runtime.Serialization;

internal struct ObjectReferenceStack
{
	private int count; //Field offset: 0x0
	private object[] objectArray; //Field offset: 0x8
	private bool[] isReferenceArray; //Field offset: 0x10
	private Dictionary<object, object> objectDictionary; //Field offset: 0x18

	internal int Count
	{
		 get { } //Length: 8
	}

	internal bool Contains(object obj) { }

	internal void EnsureSetAsIsReference(object obj) { }

	internal int get_Count() { }

	internal void Pop(object obj) { }

	internal void Push(object obj) { }

}

