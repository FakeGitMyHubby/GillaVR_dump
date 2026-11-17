namespace UnityEngine.InputSystem.Composites;

[DisplayName("Binding With One Modifier")]
[DisplayStringFormat("{modifier}+{binding}")]
public class OneModifierComposite : InputBindingComposite
{
	public enum ModifiersOrder : int
	{
		Default = null,
		Ordered = null,
		Unordered = null,
	}

	[InputControl(layout = "Button")]
	public int modifier; //Field offset: 0x10
	[InputControl]
	public int binding; //Field offset: 0x14
	[Obsolete("Use ModifiersOrder.Unordered with 'modifiersOrder' instead")]
	[Tooltip("Obsolete please use modifiers Order. If enabled, this will override the Input Consumption setting, allowing the modifier keys to be pressed after the button and the composite will still trigger.")]
	public bool overrideModifiersNeedToBePressedFirst; //Field offset: 0x18
	[Tooltip("By default it follows the Input Consumption setting to determine if the modifers keys need to be pressed first.")]
	public ModifiersOrder modifiersOrder; //Field offset: 0x1C
	private int m_ValueSizeInBytes; //Field offset: 0x20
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

	public OneModifierComposite() { }

	internal static void DetermineValueTypeAndSize(ref InputBindingCompositeContext context, int part, out Type valueType, out int valueSizeInBytes, out bool isButton) { }

	public override float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	protected override void FinishSetup(ref InputBindingCompositeContext context) { }

	public override int get_valueSizeInBytes() { }

	public override Type get_valueType() { }

	private bool ModifierIsPressed(ref InputBindingCompositeContext context) { }

	public override void ReadValue(ref InputBindingCompositeContext context, void* buffer, int bufferSize) { }

	public override object ReadValueAsObject(ref InputBindingCompositeContext context) { }

}

