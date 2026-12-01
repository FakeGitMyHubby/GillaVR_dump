namespace UnityEngine.InputSystem;

public abstract class InputControl`1 : InputControl
{
	internal InlinedArray<InputProcessor<TControl>> m_ProcessorStack; //Field offset: 0x0
	private TControl m_CachedValue; //Field offset: 0x0
	private TControl m_UnprocessedCachedValue; //Field offset: 0x0
	internal bool evaluateProcessorsEveryRead; //Field offset: 0x0

	internal InputProcessor<TControl>[] processors
	{
		 get { } //Length: 20
	}

	internal TControl unprocessedValue
	{
		 get { } //Length: 204
	}

	public TControl value
	{
		 get { } //Length: 228
	}

	public override int valueSizeInBytes
	{
		 get { } //Length: 8
	}

	public override Type valueType
	{
		 get { } //Length: 56
	}

	protected InputControl`1() { }

	internal override void AddProcessor(object processor) { }

	public override bool CompareValue(void* firstStatePtr, void* secondStatePtr) { }

	private static bool CompareValue(ref TControl firstValue, ref TControl secondValue) { }

	protected override void FinishSetup() { }

	internal InputProcessor<TControl>[] get_processors() { }

	internal TControl get_unprocessedValue() { }

	public TControl get_value() { }

	public override int get_valueSizeInBytes() { }

	public override Type get_valueType() { }

	public void ProcessValue(ref TControl value) { }

	public TControl ProcessValue(TControl value) { }

	public TControl ReadDefaultValue() { }

	public TControl ReadUnprocessedValue() { }

	public abstract TControl ReadUnprocessedValueFromState(void* statePtr) { }

	public TControl ReadUnprocessedValueFromStateWithCaching(void* statePtr) { }

	public TControl ReadValue() { }

	public override object ReadValueFromBufferAsObject(void* buffer, int bufferSize) { }

	public TControl ReadValueFromPreviousFrame() { }

	public TControl ReadValueFromState(void* statePtr) { }

	public override object ReadValueFromStateAsObject(void* statePtr) { }

	public override void ReadValueFromStateIntoBuffer(void* statePtr, void* bufferPtr, int bufferSize) { }

	public TControl ReadValueFromStateWithCaching(void* statePtr) { }

	internal TControl TryGetProcessor() { }

	public override void WriteValueFromBufferIntoState(void* bufferPtr, int bufferSize, void* statePtr) { }

	public override void WriteValueFromObjectIntoState(object value, void* statePtr) { }

	public virtual void WriteValueIntoState(TControl value, void* statePtr) { }

}

