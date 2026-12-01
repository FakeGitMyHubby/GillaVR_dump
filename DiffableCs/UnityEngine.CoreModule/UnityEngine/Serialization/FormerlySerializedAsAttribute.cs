namespace UnityEngine.Serialization;

public class FormerlySerializedAsAttribute : Attribute
{
	private string m_oldName; //Field offset: 0x10

	public FormerlySerializedAsAttribute(string oldName) { }

}

