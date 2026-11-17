namespace Fusion;

public interface IStateAuthorityChanged : Action<InputUpdateType>
{

	public void StateAuthorityChanged() { }

}

