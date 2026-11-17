namespace UnityEngine.InputSystem;

public abstract class InputBindingComposite`1 : InputBindingComposite
{

	public override int valueSizeInBytes
	{
		 get { } //Length: 8
	}

	public override Type valueType
	{
		 get { } //Length: 56
	}

	protected InputBindingComposite`1() { }

	public override int get_valueSizeInBytes() { }

	public override Type get_valueType() { }

	public abstract TValue ReadValue(ref InputBindingCompositeContext context) { }

	public override void ReadValue(ref InputBindingCompositeContext context, void* buffer, int bufferSize) { }

	public override object ReadValueAsObject(ref InputBindingCompositeContext context) { }

}

