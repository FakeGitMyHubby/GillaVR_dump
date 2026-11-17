namespace UnityEngine.InputSystem;

public abstract class InputBindingComposite
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, bool> <>9__45_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <MaskByGroups>b__45_0(string x) { }

	}

	internal static TypeTable s_Composites; //Field offset: 0x0

	public abstract int valueSizeInBytes
	{
		 get { } //Length: 0
	}

	public abstract Type valueType
	{
		 get { } //Length: 0
	}

	protected InputBindingComposite() { }

	internal void CallFinishSetup(ref InputBindingCompositeContext context) { }

	public virtual float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	protected virtual void FinishSetup(ref InputBindingCompositeContext context) { }

	public abstract int get_valueSizeInBytes() { }

	public abstract Type get_valueType() { }

	internal static string GetDisplayFormatString(string composite) { }

	public static string GetExpectedControlLayoutName(string composite, string part) { }

	[IteratorStateMachine(typeof(<GetPartNames>d__12))]
	internal static IEnumerable<string> GetPartNames(string composite) { }

	internal static Type GetValueType(string composite) { }

	public abstract void ReadValue(ref InputBindingCompositeContext context, void* buffer, int bufferSize) { }

	public abstract object ReadValueAsObject(ref InputBindingCompositeContext context) { }

}

