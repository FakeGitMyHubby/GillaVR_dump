namespace UnityEngine.TextCore.Text;

public class FastAction
{
	private LinkedList<Action> delegates; //Field offset: 0x10
	private Dictionary<Action, LinkedListNode<Action>> lookup; //Field offset: 0x18

	public FastAction() { }

}

