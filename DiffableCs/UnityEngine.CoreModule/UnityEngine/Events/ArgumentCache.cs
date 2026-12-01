namespace UnityEngine.Events;

internal class ArgumentCache : T
{
	private Object m_ObjectArgument; //Field offset: 0x10
	private string m_ObjectArgumentAssemblyTypeName; //Field offset: 0x18
	private int m_IntArgument; //Field offset: 0x20
	private float m_FloatArgument; //Field offset: 0x24
	private string m_StringArgument; //Field offset: 0x28
	private bool m_BoolArgument; //Field offset: 0x30

	public bool boolArgument
	{
		 get { } //Length: 8
	}

	public float floatArgument
	{
		 get { } //Length: 8
	}

	public int intArgument
	{
		 get { } //Length: 8
	}

	public string stringArgument
	{
		 get { } //Length: 8
	}

	public Object unityObjectArgument
	{
		 get { } //Length: 8
	}

	public string unityObjectArgumentAssemblyTypeName
	{
		 get { } //Length: 8
	}

	public ArgumentCache() { }

	public bool get_boolArgument() { }

	public float get_floatArgument() { }

	public int get_intArgument() { }

	public string get_stringArgument() { }

	public Object get_unityObjectArgument() { }

	public string get_unityObjectArgumentAssemblyTypeName() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

}

