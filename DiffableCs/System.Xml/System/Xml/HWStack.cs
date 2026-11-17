namespace System.Xml;

[DefaultMember("Item")]
internal class HWStack : T
{
	private object[] stack; //Field offset: 0x10
	private int growthRate; //Field offset: 0x18
	private int used; //Field offset: 0x1C
	private int size; //Field offset: 0x20
	private int limit; //Field offset: 0x24

	internal object Item
	{
		 get { } //Length: 116
		 set { } //Length: 172
	}

	internal int Length
	{
		 get { } //Length: 8
	}

	internal HWStack(int GrowthRate) { }

	internal HWStack(int GrowthRate, int limit) { }

	private HWStack(object[] stack, int growthRate, int used, int size) { }

	internal void AddToTop(object o) { }

	public object Clone() { }

	internal object get_Item(int index) { }

	internal int get_Length() { }

	internal object Peek() { }

	internal object Pop() { }

	internal object Push() { }

	internal void set_Item(int index, object value) { }

}

