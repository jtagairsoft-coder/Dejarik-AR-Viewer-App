using System;
using System.Collections.Generic;

namespace Unity.Screenshots
{
	public class ScreenshotManager
	{
		private class ScreenshotOperation
		{
			public Action<int, byte[]> Callback { get; set; }

			public byte[] Data { get; set; }

			public int FrameNumber { get; set; }

			public bool IsAwaiting { get; set; }

			public bool IsComplete { get; set; }

			public bool IsInUse { get; set; }

			public int MaximumHeight { get; set; }

			public int MaximumWidth { get; set; }

			public object Source { get; set; }

			public void Use()
			{
			}
		}

		private Action<byte[], object> screenshotCallbackDelegate;

		private List<ScreenshotOperation> screenshotOperations;

		private ScreenshotRecorder screenshotRecorder;

		private ScreenshotOperation GetScreenshotOperation()
		{
			return null;
		}

		public void OnEndOfFrame()
		{
		}

		private void ScreenshotCallback(byte[] data, object state)
		{
		}

		public void TakeScreenshot(object source, int frameNumber, int maximumWidth, int maximumHeight, Action<int, byte[]> callback)
		{
		}
	}
}
