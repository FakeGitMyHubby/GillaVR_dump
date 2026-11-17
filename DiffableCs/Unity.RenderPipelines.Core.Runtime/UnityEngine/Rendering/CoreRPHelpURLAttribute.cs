namespace UnityEngine.Rendering;

[AttributeUsage(20, AllowMultiple = False)]
[Conditional("UNITY_EDITOR")]
public class CoreRPHelpURLAttribute : HelpURLAttribute
{

	public CoreRPHelpURLAttribute(string pageName, string packageName = null) { }

	public CoreRPHelpURLAttribute(string pageName, string pageHash, string packageName = null) { }

}

