namespace Unity.Burst;

[Flags]
internal enum NativeDumpFlags : int
{
	None = null,
	IL = null,
	Unused = null,
	IR = null,
	IROptimized = null,
	Asm = null,
	Function = null,
	Analysis = null,
	IRPassAnalysis = null,
	ILPre = null,
	IRPerEntryPoint = null,
	All = null,
}

