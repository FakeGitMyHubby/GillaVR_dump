namespace System.Runtime.CompilerServices;

public static class RuntimeHelpers
{

	public static int OffsetToStringData
	{
		 get { } //Length: 4
	}

	[ReliabilityContract(3, 2)]
	public static void EnsureSufficientExecutionStack() { }

	public static int get_OffsetToStringData() { }

	public static int GetHashCode(object o) { }

	public static object GetObjectValue(object obj) { }

	private static void InitializeArray(Array array, nint fldHandle) { }

	public static void InitializeArray(Array array, RuntimeFieldHandle fldHandle) { }

	public static bool IsReferenceOrContainsReferences() { }

	[ReliabilityContract(3, 1)]
	public static void PrepareConstrainedRegions() { }

	private static void RunClassConstructor(nint type) { }

	public static void RunClassConstructor(RuntimeTypeHandle type) { }

	private static bool SufficientExecutionStack() { }

	public static bool TryEnsureSufficientExecutionStack() { }

}

