using System;
using System.Collections.Generic;
using System.Threading;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Unity.Screenshots
{
	public class ScreenshotRecorder
	{
		private class ScreenshotOperation
		{
			public WaitCallback EncodeCallbackDelegate;

			public Action<AsyncGPUReadbackRequest> ScreenshotCallbackDelegate;

			public Action<byte[], object> Callback { get; set; }

			public int Height { get; set; }

			public int Identifier { get; set; }

			public bool IsInUse { get; set; }

			public int MaximumHeight { get; set; }

			public int MaximumWidth { get; set; }

			public NativeArray<byte> NativeData { get; set; }

			public Texture Source { get; set; }

			public object State { get; set; }

			public ScreenshotType Type { get; set; }

			public int Width { get; set; }

			private void EncodeCallback(object state)
			{
			}

			private void SavePngToDisk(byte[] byteData)
			{
			}

			private void ScreenshotCallback(AsyncGPUReadbackRequest request)
			{
			}
		}

		private static int nextIdentifier;

		private List<ScreenshotOperation> operationPool;

		private ScreenshotOperation GetOperation()
		{
			return null;
		}

		public void Screenshot(int maximumWidth, int maximumHeight, ScreenshotType type, Action<byte[], object> callback, object state)
		{
		}

		public void Screenshot(Camera source, int maximumWidth, int maximumHeight, ScreenshotType type, Action<byte[], object> callback, object state)
		{
		}

		public void Screenshot(RenderTexture source, int maximumWidth, int maximumHeight, ScreenshotType type, Action<byte[], object> callback, object state)
		{
		}

		public void Screenshot(Texture2D source, int maximumWidth, int maximumHeight, ScreenshotType type, Action<byte[], object> callback, object state)
		{
		}

		private void ScreenshotInternal(Texture source, int maximumWidth, int maximumHeight, ScreenshotType type, Action<byte[], object> callback, object state)
		{
		}
	}
}
