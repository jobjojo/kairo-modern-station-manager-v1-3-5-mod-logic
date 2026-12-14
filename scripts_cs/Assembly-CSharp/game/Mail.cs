using data;
using java.io;
using main;

namespace game;

public class Mail
{
	private static readonly AppData apdat_;

	public int year_;

	public int month_;

	public int mailDataId_;

	public int charaDataId_;

	public int researchDataId_;

	public string args_;

	public bool read_;

	public bool itemReceived_;

	public MailData mailData_
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public Character charaData_
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public ResearchData researchData_
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	static Mail()
	{
	}

	public Mail()
	{
	}

	public Mail(int year, int month, int mailDataId, int charaDataId, int researchDataId = -1, string args = "")
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
