namespace UnityEngine.UIElements;

public struct PostProcessingMargins
{
	[DontCreateProperty]
	[SerializeField]
	private float m_Left; //Field offset: 0x0
	[DontCreateProperty]
	[SerializeField]
	private float m_Top; //Field offset: 0x4
	[DontCreateProperty]
	[SerializeField]
	private float m_Right; //Field offset: 0x8
	[DontCreateProperty]
	[SerializeField]
	private float m_Bottom; //Field offset: 0xC

	[CreateProperty]
	public float bottom
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[CreateProperty]
	public float left
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[CreateProperty]
	public float right
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[CreateProperty]
	public float top
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float get_bottom() { }

	public float get_left() { }

	public float get_right() { }

	public float get_top() { }

	public void set_bottom(float value) { }

	public void set_left(float value) { }

	public void set_right(float value) { }

	public void set_top(float value) { }

}

