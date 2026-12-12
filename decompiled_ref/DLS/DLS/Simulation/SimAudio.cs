namespace DLS.Simulation;

public class SimAudio
{
	public const int freqCount = 256;

	public readonly float[] freqsAll;

	private readonly double[] targetAmplitudesPerFreq_temp;

	public readonly double[] targetAmplitudesPerFreq;

	private readonly float[] perceptualGainCorrection;

	private bool hasInputSinceLastInit;

	private bool isSmoothing;

	public void InitFrame()
	{
	}

	public void RegisterNote(int index, uint volume)
	{
	}

	public void NotifyAllNotesRegistered(double deltaTime)
	{
	}

	public static float CalculateFrequency(double numAboveA0)
	{
		return 0f;
	}
}
