namespace UnityEngine.PlayerLoop;

[RequiredByNativeCode]
public struct TimeUpdate
{
	public delegate UpdateFunction
	{

		public UpdateFunction(object object, nint method) { }

		public virtual void Invoke() { }

	}


}

