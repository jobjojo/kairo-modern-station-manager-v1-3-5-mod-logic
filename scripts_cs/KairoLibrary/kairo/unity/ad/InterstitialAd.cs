using System;
using UnityEngine;
using kairo.unity.ui;

namespace kairo.unity.ad;

public class InterstitialAd : IDisposable
{
	public enum State
	{
		None = -1,
		Load = 0,
		Loaded = 1,
		Show = 2,
		Close = 3
	}

	private string adUnitId_;

	private static bool showLoading_;

	private AndroidJavaObject object_;

	public void SetAdUnitId(string adUnitId)
	{
	}

	public bool Load()
	{
		return false;
	}

	public void Show()
	{
	}

	public State GetState()
	{
		return State.Load;
	}

	public void Dispose()
	{
	}

	public bool IsLoaded()
	{
		return false;
	}

	public static void DisableShowLoading()
	{
	}

	public static void DrawLoading(kairo.unity.ui.Graphics g)
	{
	}
}
