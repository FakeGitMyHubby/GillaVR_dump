namespace UnityEngine.UIElements;

public struct ParameterBinding
{
	[DontCreateProperty]
	[SerializeField]
	private int m_Index; //Field offset: 0x0
	[DontCreateProperty]
	[SerializeField]
	private string m_Name; //Field offset: 0x8

	[CreateProperty]
	public int index
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[CreateProperty]
	public string name
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int get_index() { }

	public string get_name() { }

	public void set_index(int value) { }

	public void set_name(string value) { }

}

