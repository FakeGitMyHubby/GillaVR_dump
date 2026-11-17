namespace UnityEngine.Serialization;

[AttributeUsage(256, AllowMultiple = True, Inherited = False)]
[RequiredByNativeCode]
public class FormerlySerializedAsAttribute : Attribute
{
	private string m_oldName; //Field offset: 0x10

	public FormerlySerializedAsAttribute(string oldName) { }

}

