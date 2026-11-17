namespace Unity.Jobs;

public class EarlyInitHelpers
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	private static List<EarlyInitFunction> s_PendingDelegates; //Field offset: 0x0

	private static EarlyInitHelpers() { }

	public EarlyInitHelpers() { }

	public static void AddEarlyInitFunction(EarlyInitFunction func) { }

	public static void FlushEarlyInits() { }

	public static void JobReflectionDataCreationFailed(Exception ex) { }

}

