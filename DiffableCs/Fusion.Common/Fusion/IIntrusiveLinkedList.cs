namespace Fusion;

internal interface IIntrusiveLinkedList
{

	public int Count
	{
		 get { } //Length: 0
	}

	public bool IsEmpty
	{
		 get { } //Length: 0
	}

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsEmpty() { }

}

