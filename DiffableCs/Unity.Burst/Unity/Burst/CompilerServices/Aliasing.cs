namespace Unity.Burst.CompilerServices;

public static class Aliasing
{

	public static void ExpectAliased(void* a, void* b) { }

	public static void ExpectAliased(in T a, in T b) { }

	public static void ExpectAliased(void* a, in A b) { }

	public static void ExpectAliased(in B a, void* b) { }

	public static void ExpectNotAliased(void* a, void* b) { }

	public static void ExpectNotAliased(in B a, in A b) { }

	public static void ExpectNotAliased(void* a, in A b) { }

	public static void ExpectNotAliased(in B a, void* b) { }

}

