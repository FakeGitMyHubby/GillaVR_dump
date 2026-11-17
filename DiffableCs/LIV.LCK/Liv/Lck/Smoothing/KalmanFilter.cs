namespace Liv.Lck.Smoothing;

public class KalmanFilter
{
	private float _estimationErrorCovariance; //Field offset: 0x10
	private float _filteredValue; //Field offset: 0x14
	private float _kalmanGain; //Field offset: 0x18

	public KalmanFilter(float initialEstimate = null, float initialCovariance = null) { }

	public float Update(float measurement, float deltaTime, float smoothing) { }

}

