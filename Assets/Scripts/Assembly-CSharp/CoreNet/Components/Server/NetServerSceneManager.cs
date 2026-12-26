using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CoreNet.Messaging.Messages;
using CoreNet.Objects;
using UnityEngine;
using UnityEngine.Networking;

namespace CoreNet.Components.Server
{
	public class NetServerSceneManager : NetComponent
	{
		public enum ServerLoadState
		{
			LoadingScene = 0,
			WaitingReservedConnection = 1,
			WaitingClientsLoad = 2,
			WaitingClietsReady = 3,
			Complete = 4
		}

		public delegate void OnClientLoadedScene(NetworkConnection conn, NetMember member);

		public int expectedNumPlayers;

		private NetworkManager _UNetManager;

		private ServerLoadState _loadState;

		private List<NetMember> _waitingCache;

		private const float LOAD_TIME_MAX = 120f;

		private const float READY_TIME_MAX = 30f;

		private const float KICK_TIME_BOOST = 15f;

		private float timer;

		[CompilerGenerated]
		private static OnClientLoadedScene m_OnClientLoaded;

		private static readonly HashSet<string> _formerNetworkIdentityTypes;

		public ServerLoadState LoadState
		{
			get
			{
				return ServerLoadState.LoadingScene;
			}
			protected set
			{
			}
		}

		public static event OnClientLoadedScene OnClientLoaded
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private new void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnNetMemberAdded(NetMember member)
		{
		}

		private void OnNetMemberUpdated(NetMember member)
		{
		}

		private void OnNetMemberRemoved(NetMember member)
		{
		}

		private void OnClientSceneLoaded(NetSceneMessage message, NetworkConnection conn)
		{
		}

		private void TrySetMemberLoaded(NetworkConnection conn, string scene)
		{
		}

		private void OnReadyUpdate()
		{
		}

		private void Update()
		{
		}

		private void DisconnectWaitingPlayers()
		{
		}

		private void OnSceneLoaded()
		{
		}

		public void ChangeScene(string sceneName)
		{
		}

		private void CheckState()
		{
		}

		private static bool WasNetworkIdentityObject(MonoBehaviour behaviour)
		{
			return false;
		}

		public static void ActivateFormerNetworkSceneObjects()
		{
		}

		private bool IsWaitingPlayerConnection()
		{
			return false;
		}

		private bool IsWaitingPlayersReady(ref List<NetMember> waitingList)
		{
			return false;
		}

		private bool IsWaitingClientLoads(ref List<NetMember> waitingList)
		{
			return false;
		}
	}
}
