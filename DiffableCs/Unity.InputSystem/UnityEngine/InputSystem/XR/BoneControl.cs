namespace UnityEngine.InputSystem.XR;

public class BoneControl
{
	private IntegerControl <parentBoneIndex>k__BackingField; //Field offset: 0x140
	private Vector3Control <position>k__BackingField; //Field offset: 0x148
	private QuaternionControl <rotation>k__BackingField; //Field offset: 0x150

	public IntegerControl parentBoneIndex
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public Vector3Control position
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public QuaternionControl rotation
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public BoneControl() { }

	protected override void FinishSetup() { }

	public IntegerControl get_parentBoneIndex() { }

	public Vector3Control get_position() { }

	public QuaternionControl get_rotation() { }

	public override Bone ReadUnprocessedValueFromState(void* statePtr) { }

	public void set_parentBoneIndex(IntegerControl value) { }

	public void set_position(Vector3Control value) { }

	public void set_rotation(QuaternionControl value) { }

	public override void WriteValueIntoState(Bone value, void* statePtr) { }

}

