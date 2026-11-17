namespace UnityEngine.InputSystem;

public abstract class InputProcessor`1 : InputProcessor
{

	protected InputProcessor`1() { }

	public abstract TValue Process(TValue value, InputControl control) { }

	public override void Process(void* buffer, int bufferSize, InputControl control) { }

	public override object ProcessAsObject(object value, InputControl control) { }

}

