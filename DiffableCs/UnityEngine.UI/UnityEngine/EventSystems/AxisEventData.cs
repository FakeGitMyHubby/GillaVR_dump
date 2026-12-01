namespace UnityEngine.EventSystems;

public class AxisEventData : BaseEventData
{
	private Vector2 <moveVector>k__BackingField; //Field offset: 0x20
	private MoveDirection <moveDir>k__BackingField; //Field offset: 0x28

	public MoveDirection moveDir
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 moveVector
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AxisEventData(EventSystem eventSystem) { }

	public MoveDirection get_moveDir() { }

	public Vector2 get_moveVector() { }

	public void set_moveDir(MoveDirection value) { }

	public void set_moveVector(Vector2 value) { }

}

