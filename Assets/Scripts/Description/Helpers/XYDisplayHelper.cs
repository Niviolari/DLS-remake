using UnityEngine;

namespace DLS.Description
{
	// Layout of an XY display's internal data:
	// [0] width, [1] height, [2] reserved,
	// then width * height pixels (one uint per pixel),
	// and finally one uint for the clock edge state.
	public static class XYDisplayHelper
	{
		public const int HeaderSize = 3;
		public const int MinSize = 16;
		public const int MaxSize = 1024;
		public const int DefaultWidth = 64;
		public const int DefaultHeight = 64;

		public static int TotalLength(int width, int height) => HeaderSize + width * height + 1;

		public static int PixelIndex(int width, int height, int x, int y) => HeaderSize + y * width + x;

		public static int ClockStateIndex(int width, int height) => HeaderSize + width * height;

		public static (int width, int height) ReadSize(uint[] data)
		{
			if (data == null || data.Length < HeaderSize) return (DefaultWidth, DefaultHeight);

			int width = Mathf.Clamp((int)data[0], MinSize, MaxSize);
			int height = Mathf.Clamp((int)data[1], MinSize, MaxSize);
			return (width, height);
		}

		public static uint[] CreateData(int width, int height, uint[] sourceData = null)
		{
			width = Mathf.Clamp(width, MinSize, MaxSize);
			height = Mathf.Clamp(height, MinSize, MaxSize);

			uint[] result = new uint[TotalLength(width, height)];
			result[0] = (uint)width;
			result[1] = (uint)height;
			result[2] = 1;

			if (sourceData != null && sourceData.Length >= HeaderSize)
			{
				(int oldWidth, int oldHeight) = ReadSize(sourceData);
				int copyWidth = Mathf.Min(width, oldWidth);
				int copyHeight = Mathf.Min(height, oldHeight);

				for (int y = 0; y < copyHeight; y++)
				{
					for (int x = 0; x < copyWidth; x++)
					{
						int src = PixelIndex(oldWidth, oldHeight, x, y);
						int dst = PixelIndex(width, height, x, y);
						if (src < sourceData.Length) result[dst] = sourceData[src];
					}
				}
			}

			return result;
		}

		public static uint PackRgb(uint r, uint g, uint b) => ((r & 0xFF) << 16) | ((g & 0xFF) << 8) | (b & 0xFF);
	}
}
