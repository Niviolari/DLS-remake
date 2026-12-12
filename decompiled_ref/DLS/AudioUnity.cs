using UnityEngine;

public class AudioUnity : MonoBehaviour
{
	public float gain;

	public float clipThreshold;

	[Header("Info")]
	public int sampleRate;

	public int numChannels;

	public int bufferLength;

	public int numBuffers;

	public int batchesPerSecond;

	[Space]
	public float maxRawSampleLastBatch;

	public float maxProcessedSampleLastBatch;

	public double audioTime;

	public AudioState audioState;

	private void Awake()
	{
	}

	private void OnAudioFilterRead(float[] data, int numChannels)
	{
	}
}
