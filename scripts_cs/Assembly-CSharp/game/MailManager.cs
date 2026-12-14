using java.io;
using java.util;
using main;

namespace game;

public class MailManager
{
	private static MailManager instance_;

	private static AppData apdat_;

	private Vector<Mail> mailList_;

	static MailManager()
	{
	}

	private MailManager()
	{
	}

	public static void Init()
	{
	}

	private void _Init()
	{
	}

	public static void AddMail(int mailDataId, int charaDataId, int researchId = -1, string args = "")
	{
	}

	private static void AddMail(Mail mail)
	{
	}

	public static bool RemoveMail(Mail mail)
	{
		return false;
	}

	public static bool RemoveMail(int mailDataId)
	{
		return false;
	}

	public static bool RemoveMailCategoryOf(int category)
	{
		return false;
	}

	public static bool RemoveResearchMail(int category, Researcher sender)
	{
		return false;
	}

	public static void RemoveAllMails()
	{
	}

	public static int GetMailsNumTypeOf(int mailType)
	{
		return 0;
	}

	public static int GetAllMailsNum()
	{
		return 0;
	}

	public static int GetUnreadMailsNum()
	{
		return 0;
	}

	public static Mail GetMail(int index)
	{
		return null;
	}

	public static void ExecScript(Mail mail, bool execNews = true)
	{
	}

	public static void Serialize(OutputStream stream)
	{
	}

	public static void Deserialize(InputStream stream)
	{
	}

	public static void SerializeShare(OutputStream stream)
	{
	}

	public static void DeserializeShare(InputStream stream)
	{
	}
}
