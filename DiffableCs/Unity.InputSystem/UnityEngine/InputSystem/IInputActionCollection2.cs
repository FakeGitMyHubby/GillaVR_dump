namespace UnityEngine.InputSystem;

public interface IInputActionCollection2 : T, IEquatable<AnimatorControllerPlayable>, T
{

	public IEnumerable<InputBinding> bindings
	{
		 get { } //Length: 0
	}

	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = null) { }

	public int FindBinding(InputBinding mask, out InputAction action) { }

	public IEnumerable<InputBinding> get_bindings() { }

}

