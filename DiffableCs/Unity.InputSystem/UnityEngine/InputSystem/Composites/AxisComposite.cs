namespace UnityEngine.InputSystem.Composites;

public class AxisComposite
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<InternedString, string> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <get_names>b__2_0(InternedString x) { }

	}

	public int negative; //Field offset: 0x10
	public int positive; //Field offset: 0x14
	public float minValue; //Field offset: 0x18
	public float maxValue; //Field offset: 0x1C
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

