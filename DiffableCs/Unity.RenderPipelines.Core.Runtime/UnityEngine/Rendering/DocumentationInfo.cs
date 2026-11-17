namespace UnityEngine.Rendering;

public class DocumentationInfo
{
	private const string fallbackVersion = null; //Field offset: 0x0
	private const string packageDocumentationUrl = null; //Field offset: 0x0
	private const string url = null; //Field offset: 0x0

	public static string version
	{
		 get { } //Length: 64
	}

	public DocumentationInfo() { }

	public static string get_version() { }

	public static string GetDefaultPackageLink(string packageName, string packageVersion) { }

	public static string GetDefaultPackageLink(string packageName) { }

	public static string GetPackageLink(string packageName, string packageVersion, string pageName) { }

	public static string GetPackageLink(string packageName, string packageVersion, string pageName, string pageHash) { }

	public static string GetPageLink(string packageName, string pageName) { }

	public static string GetPageLink(string packageName, string pageName, string pageHash) { }

}

