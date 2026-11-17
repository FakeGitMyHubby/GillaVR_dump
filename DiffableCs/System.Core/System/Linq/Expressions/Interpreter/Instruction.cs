namespace System.Linq.Expressions.Interpreter;

internal abstract class Instruction
{

	public virtual int ConsumedContinuations
	{
		 get { } //Length: 8
	}

	public virtual int ConsumedStack
	{
		 get { } //Length: 8
	}

	public int ContinuationsBalance
	{
		 get { } //Length: 60
	}

	public abstract string InstructionName
	{
		 get { } //Length: 0
	}

	public virtual int ProducedContinuations
	{
		 get { } //Length: 8
	}

	public virtual int ProducedStack
	{
		 get { } //Length: 8
	}

	public int StackBalance
	{
		 get { } //Length: 60
	}

	protected Instruction() { }

	public virtual int get_ConsumedContinuations() { }

	public virtual int get_ConsumedStack() { }

	public int get_ContinuationsBalance() { }

	public abstract string get_InstructionName() { }

	public virtual int get_ProducedContinuations() { }

	public virtual int get_ProducedStack() { }

	public int get_StackBalance() { }

	protected static void NullCheck(object o) { }

	public abstract int Run(InterpretedFrame frame) { }

	public virtual string ToDebugString(int instructionIndex, object cookie, Func<int, int> labelIndexer, IReadOnlyList<object> objects) { }

	public override string ToString() { }

}

