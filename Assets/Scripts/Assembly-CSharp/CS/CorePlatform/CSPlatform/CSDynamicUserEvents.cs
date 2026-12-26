using CS.Platform;
using CS.Platform.Systems.User;

namespace CS.CorePlatform.CSPlatform
{
	public class CSDynamicUserEvents : CSUserEvents
	{
		public override void ClearMain()
		{
		}

		public override void UserLeave(int controller)
		{
		}

		public override bool UserJoined(int controller)
		{
			return false;
		}

		private void OnUserJoined(TaskResult<LocalID, int> obj)
		{
		}

		public TaskResult<LocalID> StartCheckingUser(LocalID local, bool showmessage = false)
		{
			return null;
		}

		public override void UpdateOnlinePermistion(int controller = -1)
		{
		}

		public override void OnAllowedComplete(TaskResult<LocalID> obj)
		{
		}

		public override TryOnlineResult TryToGoOnline(bool showMessage)
		{
			return TryOnlineResult.PASS;
		}

		public override TryOnlineResult TryToGoOnline(int controller, bool showMessage)
		{
			return TryOnlineResult.PASS;
		}

		public override bool ShowOnlineFailReason(int controller)
		{
			return false;
		}
	}
}
