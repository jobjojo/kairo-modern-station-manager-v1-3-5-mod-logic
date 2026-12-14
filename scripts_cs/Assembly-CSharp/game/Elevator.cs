using System.Collections.Generic;
using java.io;
using java.util;
using main;

namespace game;

public class Elevator
{
	private static AppData apdat_;

	public const int STATE_OPEN = 0;

	public const int STATE_WAIT = 1;

	public const int STATE_CLOSE = 2;

	public const int STATE_MOVE = 3;

	public const int STATE_STAY = 4;

	private const int OPEN_FRAME = 3;

	private const int WAIT_FRAME = 20;

	private const int CLOSE_FRAME = 3;

	private const int MOVE_FRAME = 2;

	private int xi_;

	private int yi_;

	private int baseFloor_;

	private int currentFloor_;

	private int frame_;

	private int state_;

	private int moveDir_;

	private Vector<Human> humans_;

	private Queue<int> queue_;

	private Map map_;

	static Elevator()
	{
	}

	public Elevator(Map map)
	{
	}

	public Elevator(Map map, int floor, int xi, int yi)
	{
	}

	private int GetLocalHeight()
	{
		return 0;
	}

	public int GetHeight()
	{
		return 0;
	}

	public bool TakeHuman(Human h)
	{
		return false;
	}

	private void TakeHumans()
	{
	}

	private void DownHuman(Human h, int wait)
	{
	}

	private void DownHumans()
	{
	}

	private void Open()
	{
	}

	private void Wait()
	{
	}

	private void Close()
	{
	}

	private void Move()
	{
	}

	private void Stay()
	{
	}

	public void Update()
	{
	}

	public void OnRequest(int floor)
	{
	}

	private void EnqueueFloor(int floor)
	{
	}

	public bool IsFloorRequested(int floor)
	{
		return false;
	}

	private static int GetFloorHeight(int floor)
	{
		return 0;
	}

	public int GetCurrentFloor()
	{
		return 0;
	}

	public int GetBaseFloor()
	{
		return 0;
	}

	public int GetXi()
	{
		return 0;
	}

	public int GetYi()
	{
		return 0;
	}

	public int GetState()
	{
		return 0;
	}

	public int GetFrame()
	{
		return 0;
	}

	public void DestructEnd()
	{
	}

	public bool IsRiding(Human human)
	{
		return false;
	}

	public void AddHuman(Human human)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
