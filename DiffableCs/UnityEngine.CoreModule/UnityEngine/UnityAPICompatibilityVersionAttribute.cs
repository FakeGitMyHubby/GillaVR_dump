namespace UnityEngine;

[AttributeUsage(1, AllowMultiple = False)]
public class UnityAPICompatibilityVersionAttribute : Attribute
{
	private string _version; //Field offset: 0x10

	public UnityAPICompatibilityVersionAttribute(string version, bool checkOnlyUnityVersion) { }

}

