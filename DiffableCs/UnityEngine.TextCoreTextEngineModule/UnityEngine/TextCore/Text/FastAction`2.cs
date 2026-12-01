namespace UnityEngine.TextCore.Text;

public class FastAction`2
{
	private LinkedList<Action<T, A>> delegates; //Field offset: 0x0
	private Dictionary<Action<T, A>, LinkedListNode<Action<T, A>>> lookup; //Field offset: 0x0

	public FastAction`2() { }

	public void Call(T a, A b) { }

}

