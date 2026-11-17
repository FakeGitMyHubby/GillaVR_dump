namespace UnityEngine.Rendering;

[AttributeUsage(256, Inherited = True)]
public abstract class ResourcePathsBaseAttribute : Attribute
{

	protected ResourcePathsBaseAttribute(string[] paths, bool isField, SearchType location) { }

}

