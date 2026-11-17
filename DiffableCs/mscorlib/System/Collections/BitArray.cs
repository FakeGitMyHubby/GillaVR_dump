namespace System.Collections;

[DefaultMember("Item")]
public sealed class BitArray : T, T, T
{
	internal class StackDebugView
	{

	}

	private int[] m_array; //Field offset: 0x10
	private int m_length; //Field offset: 0x18
	private int _version; //Field offset: 0x1C
	private object _syncRoot; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 8
	}

	public bool IsSynchronized
	{
		 get { } //Length: 8
	}

	public bool Item
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int Length
	{
		 get { } //Length: 8
		 set { } //Length: 408
	}

	public object SyncRoot
	{
		 get { } //Length: 112
	}

	public BitArray(int length) { }

	public BitArray(int length, bool defaultValue) { }

	public BitArray(BitArray bits) { }

	public object Clone() { }

	public void CopyTo(Array array, int index) { }

	public bool Get(int index) { }

	public int get_Count() { }

	public bool get_IsSynchronized() { }

	public bool get_Item(int index) { }

	public int get_Length() { }

	public object get_SyncRoot() { }

	private static int GetArrayLength(int n, int div) { }

	public IEnumerator GetEnumerator() { }

	public BitArray Or(BitArray value) { }

	public void Set(int index, bool value) { }

	public void set_Item(int index, bool value) { }

	public void set_Length(int value) { }

	public void SetAll(bool value) { }

}

