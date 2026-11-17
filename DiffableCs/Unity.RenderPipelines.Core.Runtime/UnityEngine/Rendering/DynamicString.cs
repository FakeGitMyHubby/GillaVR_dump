namespace UnityEngine.Rendering;

[DebuggerDisplay("Size = {size} Capacity = {capacity}")]
public class DynamicString
{

	public DynamicString() { }

	public DynamicString(string s) { }

	public DynamicString(int capacity) { }

	public void Append(string s) { }

	public void Append(DynamicString s) { }

	public override string ToString() { }

}

