namespace Unity.Scripting;

[NullableContext(1)]
internal interface IScriptingCoreDebug
{

	public void Assert(bool condition) { }

	public void AssertMsg(bool condition, string message) { }

	public bool IsDiagnosticSwitchEnabled(string name) { }

	public void Log(string message) { }

	public void LogError(string message) { }

	public bool RunAssemblyLoadContextLeakDetection(List<nint> assemblyLoadContextWeakHandles) { }

}

