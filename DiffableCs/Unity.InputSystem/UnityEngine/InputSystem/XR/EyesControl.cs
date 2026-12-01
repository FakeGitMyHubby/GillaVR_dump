namespace UnityEngine.InputSystem.XR;

public class EyesControl
{
	private Vector3Control <leftEyePosition>k__BackingField; //Field offset: 0x198
	private QuaternionControl <leftEyeRotation>k__BackingField; //Field offset: 0x1A0
	private Vector3Control <rightEyePosition>k__BackingField; //Field offset: 0x1A8
	private QuaternionControl <rightEyeRotation>k__BackingField; //Field offset: 0x1B0
	private Vector3Control <fixationPoint>k__BackingField; //Field offset: 0x1B8
	private AxisControl <leftEyeOpenAmount>k__BackingField; //Field offset: 0x1C0
	private AxisControl <rightEyeOpenAmount>k__BackingField; //Field offset: 0x1C8

	public Vector3Control fixationPoint
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public AxisControl leftEyeOpenAmount
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public Vector3Control leftEyePosition
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public QuaternionControl leftEyeRotation
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public AxisControl rightEyeOpenAmount
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public Vector3Control rightEyePosition
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public QuaternionControl rightEyeRotation
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public EyesControl() { }

	protected override void FinishSetup() { }

	public Vector3Control get_fixationPoint() { }

	public AxisControl get_leftEyeOpenAmount() { }

	public Vector3Control get_leftEyePosition() { }

	public QuaternionControl get_leftEyeRotation() { }

	public AxisControl get_rightEyeOpenAmount() { }

	public Vector3Control get_rightEyePosition() { }

	public QuaternionControl get_rightEyeRotation() { }

	public override Eyes ReadUnprocessedValueFromState(void* statePtr) { }

	public void set_fixationPoint(Vector3Control value) { }

	public void set_leftEyeOpenAmount(AxisControl value) { }

	public void set_leftEyePosition(Vector3Control value) { }

	public void set_leftEyeRotation(QuaternionControl value) { }

	public void set_rightEyeOpenAmount(AxisControl value) { }

	public void set_rightEyePosition(Vector3Control value) { }

	public void set_rightEyeRotation(QuaternionControl value) { }

	public override void WriteValueIntoState(Eyes value, void* statePtr) { }

}

