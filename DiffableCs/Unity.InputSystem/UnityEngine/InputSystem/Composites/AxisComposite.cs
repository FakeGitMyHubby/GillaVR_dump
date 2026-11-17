namespace UnityEngine.InputSystem.Composites;

[DisplayName("Positive/Negative Binding")]
[DisplayStringFormat("{negative}/{positive}")]
public class AxisComposite
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InternedString, string> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <get_names>b__2_0(InternedString x) { }

	}

	[InputControl(layout = "Axis")]
	public int negative; //Field offset: 0x10
	[InputControl(layout = "Axis")]
	public int positive; //Field offset: 0x14
	[Tooltip("Value to return when the negative side is fully actuated.")]
	public float minValue; //Field offset: 0x18
	[Tooltip("Value to return when the positive side is fully actuated.")]
	public float maxValue; //Field offset: 0x1C
	[Tooltip("If both the positive and negative side are actuated, decides what value to return. 'Neither' (default) means that the resulting value is the midpoint between min and max. 'Positive' means that max will be returned. 'Negative' means that min will be returned.")]
	public WhichSideWins whichSideWins; //Field offset: 0x20

	public float midPoint
	{
		 get { } //Length: 20
	}

	public AxisComposite() { }

	public override float EvaluateMagnitude(ref InputBindingCompositeContext context) { }

	public float get_midPoint() { }

	public override float ReadValue(ref InputBindingCompositeContext context) { }

}

