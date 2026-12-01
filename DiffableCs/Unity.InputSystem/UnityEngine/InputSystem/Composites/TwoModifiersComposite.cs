namespace UnityEngine.InputSystem.Composites;

public class TwoModifiersComposite : InputBindingComposite
{
	public enum ModifiersOrder : int
	{
		Default = null,
		Ordered = null,
		Unordered = null,
	}

	public int modifier1; //Field offset: 0x10
	public int modifier2; //Field offset: 0x14
	public int binding; //Field offset: 0x18
	public bool overrideModifiersNeedToBePressedFirst; //Field offset: 0x1C
	public ModifiersOrder modifiersOrder; //Field offset: 0x20
	private int m_ValueSizeInBytes; //Field offset: 0x24
	private Type m_ValueType; //Field offset: 0x28
	private bool m_BindingIsButton; //Field offset: 0x30

	public override int valueSizeInBytes
	{
		 get { } //Length: 8
	}

	public override Type valueType
	{
		 get { } //Length: 8
	}

	public TwoModifiersComposite() { }

	public override float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	protected override void FinishSetup(ref InputBindingCompositeContext context) { }

	public override int get_valueSizeInBytes() { }

	public override Type get_valueType() { }

	private bool ModifiersArePressed(ref InputBindingCompositeContext context) { }

	public override void ReadValue(ref InputBindingCompositeContext context, void* buffer, int bufferSize) { }

	public override object ReadValueAsObject(ref InputBindingCompositeContext context) { }

}

