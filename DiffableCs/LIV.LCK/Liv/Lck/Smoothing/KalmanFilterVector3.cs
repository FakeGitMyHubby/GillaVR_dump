namespace Liv.Lck.Smoothing;

public class KalmanFilterVector3
{
	private KalmanFilter _filterX; //Field offset: 0x10
	private KalmanFilter _filterY; //Field offset: 0x18
	private KalmanFilter _filterZ; //Field offset: 0x20

	public KalmanFilterVector3(Vector3 initialEstimate = null, float initialCovariance = null) { }

	public Vector3 Update(Vector3 measurement, float deltaTime, float smoothing) { }

}

