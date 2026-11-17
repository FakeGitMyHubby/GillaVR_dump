namespace UnityEngine.InputSystem;

public struct InputActionProperty : T10, T, T10
{
	[SerializeField]
	private bool m_UseReference; //Field offset: 0x0
	[SerializeField]
	private InputAction m_Action; //Field offset: 0x8
	[SerializeField]
	private InputActionReference m_Reference; //Field offset: 0x10

	public InputAction action
	{
		 get { } //Length: 148
	}

	public InputActionReference reference
	{
		 get { } //Length: 24
	}

	internal InputAction serializedAction
	{
		 get { } //Length: 8
	}

	internal InputActionReference serializedReference
	{
		 get { } //Length: 8
	}

	public InputActionProperty(InputAction action) { }

	public InputActionProperty(InputActionReference reference) { }

	public bool Equals(InputActionProperty other) { }

	public bool Equals(InputAction other) { }

	public bool Equals(InputActionReference other) { }

	public override bool Equals(object obj) { }

	public InputAction get_action() { }

	public InputActionReference get_reference() { }

	internal InputAction get_serializedAction() { }

	internal InputActionReference get_serializedReference() { }

	public override int GetHashCode() { }

	public static bool op_Equality(InputActionProperty left, InputActionProperty right) { }

	public static bool op_Inequality(InputActionProperty left, InputActionProperty right) { }

}

