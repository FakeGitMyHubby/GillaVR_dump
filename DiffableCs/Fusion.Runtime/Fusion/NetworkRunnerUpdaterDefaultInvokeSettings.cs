namespace Fusion;

public struct NetworkRunnerUpdaterDefaultInvokeSettings : T
{
	public Type ReferencePlayerLoopSystem; //Field offset: 0x0
	public FusionPlayerLoopSystemAddMode AddMode; //Field offset: 0x8

	[IsReadOnly]
	public bool Equals(NetworkRunnerUpdaterDefaultInvokeSettings other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Equality(NetworkRunnerUpdaterDefaultInvokeSettings left, NetworkRunnerUpdaterDefaultInvokeSettings right) { }

	public static bool op_Inequality(NetworkRunnerUpdaterDefaultInvokeSettings left, NetworkRunnerUpdaterDefaultInvokeSettings right) { }

	[IsReadOnly]
	public override string ToString() { }

}

