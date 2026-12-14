using data;
using java.io;
using java.util;
using main;

namespace game;

public class Train
{
	private static AppData apdat_;

	public const int STATE_OUT_OF_MAP = 0;

	public const int STATE_RUN = 1;

	public const int STATE_SPEED_DOWN = 2;

	public const int STATE_WAITING_OEPN_DOOR = 3;

	public const int STATE_OEPN_DOOR = 4;

	public const int STATE_STOP = 5;

	public const int STATE_PRE_CLOSE_DOOR = 6;

	public const int STATE_CLOSE_DOOR = 7;

	public const int STATE_WAITING_DEPARTURE = 8;

	public const int STATE_SPEED_UP = 9;

	public const int NO_PLATFORM = -1;

	public const int STOPPING_TIME_MIN_MINUTE = 40;

	private static readonly int STOPPING_TIME_MIN;

	public float x_;

	public float y_;

	public int floor_;

	public int dir_;

	public int frame_;

	public int speedMax_;

	public float speed_;

	public int platformNo_;

	public int state_;

	public int stoppingFrame_;

	public int doorFrame_;

	public int waitFrame_;

	public int targetChipXi_;

	public int targetChipYi_;

	public Vector<Car> cars_;

	public int seasonEventId_;

	public int seasonEventCharaId_;

	public int seasonEventSpecialCharaId_;

	public int seasonEventCharasNum_;

	public Map map_;

	public int drawX_;

	public int drawY_;

	public int depth_;

	public static float ACCEL;

	public static float DECEL;

	private static readonly int[] SPEEDS;

	static Train()
	{
	}

	public Train(Map map)
	{
	}

	public Train(Map map, int floor, int platformNo)
	{
	}

	public void Init(Map map, int floor, int platformNo)
	{
	}

	public void Reset()
	{
	}

	public void SetPosition(float x, float y, int dir)
	{
	}

	public void SetTargetChip(int xi, int yi)
	{
	}

	public int GetHeight()
	{
		return 0;
	}

	public void UpdatePaintInfo(int offsetX, int offsetY, int layer)
	{
	}

	public int GetDepth(int baseDepth, int offsetY)
	{
		return 0;
	}

	public void PreapreAppearance()
	{
	}

	public bool Update()
	{
		return false;
	}

	private bool Move()
	{
		return false;
	}

	private int GetMaxSpeed()
	{
		return 0;
	}

	private float GetAccel()
	{
		return 0f;
	}

	private float GetDecel()
	{
		return 0f;
	}

	private void TakeHumans()
	{
	}

	public bool TakeHuman(Human human)
	{
		return false;
	}

	public void AddCar(Car car)
	{
	}

	public void ChangeCarModelId(int carNo, int carModelId)
	{
	}

	public CarModel GetCarModel(int carNo)
	{
		return null;
	}

	public CarModel[] MakeCarModelArray()
	{
		return null;
	}

	public int CountPassengers()
	{
		return 0;
	}

	public int SumCapacity()
	{
		return 0;
	}

	public int ComputePassengerRate()
	{
		return 0;
	}

	private RouteData GetRoute()
	{
		return null;
	}

	private int GetPassengersNumMax()
	{
		return 0;
	}

	public int GetPassengersNum()
	{
		return 0;
	}

	public int GetPassengersNumPerCar()
	{
		return 0;
	}

	private int GetQualityRate()
	{
		return 0;
	}

	public int GetDownPassengersNum()
	{
		return 0;
	}

	public int GetDownPassengersNumPerCar()
	{
		return 0;
	}

	private int GetTimeZonePassengerRate()
	{
		return 0;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
