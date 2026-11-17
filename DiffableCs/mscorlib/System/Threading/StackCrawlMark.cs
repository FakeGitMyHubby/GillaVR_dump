namespace System.Threading;

internal enum StackCrawlMark : int
{
	LookForMe = null,
	LookForMyCaller = null,
	LookForMyCallersCaller = null,
	LookForThread = null,
}

