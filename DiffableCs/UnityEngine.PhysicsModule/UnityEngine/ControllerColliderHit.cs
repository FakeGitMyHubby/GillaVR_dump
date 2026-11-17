namespace UnityEngine;

[RequiredByNativeCode]
public class ControllerColliderHit
{
	private static readonly ControllerColliderHit s_ReusableCollision; //Field offset: 0x0
	internal CharacterController m_Controller; //Field offset: 0x10
	internal Collider m_Collider; //Field offset: 0x18
	internal Vector3 m_Point; //Field offset: 0x20
	internal Vector3 m_Normal; //Field offset: 0x2C
	internal Vector3 m_MoveDirection; //Field offset: 0x38
	internal float m_MoveLength; //Field offset: 0x44
	internal int m_Push; //Field offset: 0x48

	private static ControllerColliderHit() { }

	public ControllerColliderHit() { }

	[RequiredByNativeCode]
	private static ControllerColliderHit Create(CharacterController controller, Collider collider, Vector3 point, Vector3 normal, Vector3 moveDirection, float moveLength) { }

	private void SetAllFields(CharacterController controller, Collider collider, Vector3 point, Vector3 normal, Vector3 moveDirection, float moveLength) { }

	[RequiredByNativeCode]
	private static void Update(ControllerColliderHit hit, CharacterController controller, Collider collider, Vector3 point, Vector3 normal, Vector3 moveDirection, float moveLength) { }

}

