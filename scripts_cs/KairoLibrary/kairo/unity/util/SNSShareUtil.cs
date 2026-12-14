using System.Collections;
using UnityEngine;

namespace kairo.unity.util;

public static class SNSShareUtil
{
	public delegate void OnCaptureCompleted();

	private class ShareBehaviour : MonoBehaviour
	{
	}

	public static void ShareText(string text, string url)
	{
	}

	public static void ShareScreenshot(string text, string url, OnCaptureCompleted method = null)
	{
	}

	private static void Share(string text, string url, string imagePath = null)
	{
	}

	private static IEnumerator Share(GameObject obj, string text, string url, string imagePath = null)
	{
		return null;
	}

	private static string[] GetCaptureTables()
	{
		return null;
	}
}
