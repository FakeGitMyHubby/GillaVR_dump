namespace Fusion;

[Extension]
public static class HostProfilerCounterExtensions
{

	[Extension]
	public static void Add(in HostProfilerCounter<int> marker) { }

	[Extension]
	public static void Add(in HostProfilerCounter<float> counter) { }

}

