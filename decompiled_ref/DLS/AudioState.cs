using DLS.Simulation;

public class AudioState
{
	public enum WaveType
	{
		Sin,
		Square,
		Saw
	}

	private const WaveType waveType = WaveType.Square;

	private const int waveIterations = 20;

	public readonly SimAudio simAudio;

	public float Sample(double time)
	{
		return 0f;
	}

	private static float Wave(double phase)
	{
		return 0f;
	}

	private static float SquareWave(double t, int numIterations = 20)
	{
		return 0f;
	}
}
