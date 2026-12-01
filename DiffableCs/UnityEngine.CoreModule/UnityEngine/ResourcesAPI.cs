namespace UnityEngine;

public class ResourcesAPI
{
	private static ResourcesAPI s_DefaultAPI; //Field offset: 0x0
	private static ResourcesAPI <overrideAPI>k__BackingField; //Field offset: 0x8

	internal static ResourcesAPI ActiveAPI
	{
		 get { } //Length: 168
	}

	public static ResourcesAPI overrideAPI
	{
		 get { } //Length: 88
	}

	private static ResourcesAPI() { }

	protected internal ResourcesAPI() { }

	protected internal virtual Object[] FindObjectsOfTypeAll(Type systemTypeInstance) { }

	protected internal virtual Shader FindShaderByName(string name) { }

	internal static ResourcesAPI get_ActiveAPI() { }

	public static ResourcesAPI get_overrideAPI() { }

	protected internal virtual Object Load(string path, Type systemTypeInstance) { }

	protected internal virtual Object[] LoadAll(string path, Type systemTypeInstance) { }

	protected internal virtual ResourceRequest LoadAsync(string path, Type systemTypeInstance) { }

	protected internal virtual void UnloadAsset(Object assetToUnload) { }

}

