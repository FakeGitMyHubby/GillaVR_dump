namespace UnityEngine.InputSystem;

public abstract class InputControl`1 : InputControl
{
	internal InlinedArray<InputProcessor<TValue>> m_ProcessorStack; //Field offset: 0x0
	private TValue m_CachedValue; //Field offset: 0x0
	private TValue m_UnprocessedCachedValue; //Field offset: 0x0
	internal bool evaluateProcessorsEveryRead; //Field offset: 0x0

	internal InputProcessor<TValue>[] processors
	{
		 get { } //Length: 20
	}

	[IsReadOnly]
	internal TValue unprocessedValue
	{
		 get { } //Length: 204
	}

	[IsReadOnly]
	public TValue value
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

	private static bool CompareValue(ref TValue firstValue, ref TValue secondValue) { }

	protected override void FinishSetup() { }

	internal InputProcessor<TValue>[] get_processors() { }

	internal TValue get_unprocessedValue() { }

	public TValue get_value() { }

	public override int get_valueSizeInBytes() { }

	public override Type get_valueType() { }

	public void ProcessValue(ref TValue value) { }

	public TValue ProcessValue(TValue value) { }

	public TValue ReadDefaultValue() { }

	public TValue ReadUnprocessedValue() { }

	public abstract TValue ReadUnprocessedValueFromState(void* statePtr) { }

	public TValue ReadUnprocessedValueFromStateWithCaching(void* statePtr) { }

	public TValue ReadValue() { }

	public override object ReadValueFromBufferAsObject(void* buffer, int bufferSize) { }

	public TValue ReadValueFromPreviousFrame() { }

	public TValue ReadValueFromState(void* statePtr) { }

	public override object ReadValueFromStateAsObject(void* statePtr) { }

	public override void ReadValueFromStateIntoBuffer(void* statePtr, void* bufferPtr, int bufferSize) { }

	public TValue ReadValueFromStateWithCaching(void* statePtr) { }

	internal TProcessor TryGetProcessor() { }

	public override void WriteValueFromBufferIntoState(void* bufferPtr, int bufferSize, void* statePtr) { }

	public override void WriteValueFromObjectIntoState(object value, void* statePtr) { }

	public virtual void WriteValueIntoState(TValue value, void* statePtr) { }

}

