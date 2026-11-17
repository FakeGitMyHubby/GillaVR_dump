namespace UnityEngine;

[MovedFrom(True, "UnityEditor", "UnityEditor", null)]
public class ExpressionEvaluator
{
	private enum Associativity : int
	{
		Left = null,
		Right = null,
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal class Expression
	{
		internal readonly string[] rpnTokens; //Field offset: 0x10
		internal readonly bool hasVariables; //Field offset: 0x18

		internal Expression(string expression) { }

		public override bool Equals(object obj) { }

		public bool Evaluate(ref T value, int index = null, int count = null) { }

		public override int GetHashCode() { }

		public override string ToString() { }

	}

	private enum Op : int
	{
		Add = null,
		Sub = null,
		Mul = null,
		Div = null,
		Mod = null,
		Neg = null,
		Pow = null,
		Sqrt = null,
		Sin = null,
		Cos = null,
		Tan = null,
		Floor = null,
		Ceil = null,
		Round = null,
		Rand = null,
		Linear = null,
	}

	private class Operator
	{
		public readonly Op op; //Field offset: 0x10
		public readonly int precedence; //Field offset: 0x14
		public readonly Associativity associativity; //Field offset: 0x18
		public readonly int inputs; //Field offset: 0x1C

		public Operator(Op op, int precedence, int inputs, Associativity associativity) { }

	}

	private struct PcgRandom
	{
		private readonly ulong increment; //Field offset: 0x0
		private ulong state; //Field offset: 0x8

		public PcgRandom(ulong state = null, ulong sequence = null) { }

		public uint GetUInt() { }

		private static uint RotateRight(uint v, int rot) { }

		private void Step() { }

		private static uint XshRr(ulong s) { }

	}

	public enum ReflectionProbeEvent : int
	{
		ReflectionProbeAdded = null,
		ReflectionProbeRemoved = null,
	}

	private static PcgRandom s_Random; //Field offset: 0x0
	private static Dictionary<string, Operator> s_Operators; //Field offset: 0x10

	private static ExpressionEvaluator() { }

	internal static bool Evaluate(string expression, out T value, out Expression delayed) { }

	private static bool EvaluateDouble(string[] tokens, ref double value, int index, int count) { }

	private static double EvaluateOp(double[] values, Op op, int index, int count) { }

	private static bool EvaluateTokens(string[] tokens, ref T value, int index, int count) { }

	private static List<string> ExpressionToTokens(string expression, out bool hasVariables) { }

	private static List<string> FixUnaryOperators(List<string> tokens) { }

	private static string[] InfixToRPN(List<string> tokens) { }

	private static bool IsCommand(string token) { }

	private static bool IsDelayedFunction(string token) { }

	private static bool IsOperator(string token) { }

	private static bool IsVariable(string token) { }

	private static bool NeedToPop(Stack<string> operatorStack, Operator newOperator) { }

	private static string PreFormatExpression(string expression) { }

	private static Operator TokenToOperator(string token) { }

	private static bool TryParse(string expression, out T result) { }

}

