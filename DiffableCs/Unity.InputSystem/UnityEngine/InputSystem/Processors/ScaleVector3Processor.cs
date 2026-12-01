namespace UnityEngine.InputSystem.Processors;

public class ScaleVector3Processor
{
	public float x; //Field offset: 0x10
	public float y; //Field offset: 0x14
	public float z; //Field offset: 0x18

	public ScaleVector3Processor() { }

	public override Vector3 Process(Vector3 value, InputControl control) { }

	public override string ToString() { }

}

