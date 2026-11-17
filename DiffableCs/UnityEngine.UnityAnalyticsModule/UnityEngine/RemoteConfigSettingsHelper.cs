namespace UnityEngine;

internal static class RemoteConfigSettingsHelper
{
	public delegate UpdatedEventHandler
	{

		public UpdatedEventHandler(object object, nint method) { }

		public virtual void Invoke() { }

	}


}

