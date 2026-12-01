namespace Fusion;

public struct NetworkRunnerUpdaterDefaultInvokeSettings : IWebSocketReceiveResultGetter<TResult>
{
	public Type ReferencePlayerLoopSystem; //Field offset: 0x0
	public FusionPlayerLoopSystemAddMode AddMode; //Field offset: 0x8

	public bool Equals(NetworkRunnerUpdaterDefaultInvokeSettings other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static bool op_Equality(NetworkRunnerUpdaterDefaultInvokeSettings left, NetworkRunnerUpdaterDefaultInvokeSettings right) { }

	public static bool op_Inequality(NetworkRunnerUpdaterDefaultInvokeSettings left, NetworkRunnerUpdaterDefaultInvokeSettings right) { }

	public override string ToString() { }

}

