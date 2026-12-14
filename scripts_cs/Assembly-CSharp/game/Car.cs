using data;
using java.io;
using main;

namespace game;

public class Car
{
	public const int FRONT = 0;

	public const int MIDDLE = 1;

	public const int REAR = 2;

	public const int PASSENGER_GET_OFF = 0;

	public const int PASSENGER_GOT_ON = 1;

	public const int PASSENGER_KEEP = 2;

	public const int PASSENGER_END = 3;

	private static AppData apdat_;

	public int modelId_;

	private int[] passengersNum_;

	private static readonly int[] HUMAN_DOWN_FUKIDASHI;

	public int index_;

	public Train train_;

	public float x_;

	public float y_;

	public int depth_;

	static Car()
	{
	}

	public Car(Train train, int index)
	{
	}

	public Car(Train train, int index, CarModel model)
	{
	}

	public Car(Train train, int index, int modelId)
	{
	}

	public CarModel GetModel()
	{
		return null;
	}

	public void PreapreAppearance()
	{
	}

	public bool HasDoor()
	{
		return false;
	}

	public int GetPassengersNum()
	{
		return 0;
	}

	public void AddPassenger(int num)
	{
	}

	public void AddGetOffPassenger(int num)
	{
	}

	public void SetGetOffPassenger(int num)
	{
	}

	public int GetCapacity()
	{
		return 0;
	}

	public void DownPassenger()
	{
	}

	private void DownPassenger(int x, int y)
	{
	}

	public MapChip GetMapChip()
	{
		return null;
	}

	public void UpdatePaintInfo(int offsetX, int offsetY)
	{
	}

	public int GetPlaceInTrainSet()
	{
		return 0;
	}

	public static int GetPlaceInTrainSet(int index, int num, int dir, bool isPull)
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
