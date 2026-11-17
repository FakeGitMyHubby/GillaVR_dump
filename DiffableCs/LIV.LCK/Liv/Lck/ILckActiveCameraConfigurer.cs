namespace Liv.Lck;

internal interface ILckActiveCameraConfigurer
{

	public LckResult ActivateCameraById(string cameraId, string monitorId = null) { }

	public LckResult<ILckCamera> GetActiveCamera() { }

	public LckResult StopActiveCamera() { }

}

