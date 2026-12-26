using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CoreNet.Config;
using CoreNet.Model;
using UnityEngine;
using UnityEngine.Networking;

namespace CoreNet
{
	[RequireComponent(typeof(NetModel))]
	public class NetworkManager : MonoBehaviour
	{
		public delegate void Handler();

		[CompilerGenerated]
		private sealed class _003CWaitForSceneChangeComplete_003Ed__74 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CWaitForSceneChangeComplete_003Ed__74(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public static NetworkManager singleton;

		public static ServerConfig NetServerConfig;

		private bool _clientConnectionCompleted;

		private NetModel _Model;

		public bool autoCreatePlayer;

		public GameObject playerPrefab;

		public LogFilter.FilterLevel logLevel;

		public PlayerSpawnMethod playerSpawnMethod;

		public string networkAddress;

		public int networkPort;

		public string serverBindAddress;

		public static AsyncOperation LoadActive;

		public static string networkSceneName;

		[CompilerGenerated]
		private static Handler m_OnNetworkSceneLoaded;

		[CompilerGenerated]
		private static Handler m_OnClientPreLoad;

		[CompilerGenerated]
		private static Handler m_OnClientStarted;

		[CompilerGenerated]
		private static Handler m_OnClientConnected;

		[CompilerGenerated]
		private static Handler m_OnClientStopped;

		[CompilerGenerated]
		private static Handler m_OnLocalClientStarted;

		[CompilerGenerated]
		private static Handler m_OnLocalClientStopped;

		[CompilerGenerated]
		private static Handler m_OnServerPreLoad;

		[CompilerGenerated]
		private static Handler m_OnServerStarted;

		[CompilerGenerated]
		private static Handler m_OnPreServerStopped;

		[CompilerGenerated]
		private static Handler m_OnServerStopped;

		[CompilerGenerated]
		private static Handler m_OnHostStarted;

		[CompilerGenerated]
		private static Handler m_OnHostStopped;

		[CompilerGenerated]
		private static Handler m_OnNetCleanup;

		[CompilerGenerated]
		private static Handler m_OnReadyUpdate;

		[CompilerGenerated]
		private static Handler m_OnConnectFailed;

		public const int LocalConnectionId = 0;

		private bool _localClientStarted;

		public bool ClientConnecting => false;

		public static event Handler OnNetworkSceneLoaded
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

		public static event Handler OnClientPreLoad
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

		public static event Handler OnClientStarted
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

		public static event Handler OnClientConnected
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

		public static event Handler OnClientStopped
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

		public static event Handler OnLocalClientStarted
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

		public static event Handler OnLocalClientStopped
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

		public static event Handler OnServerPreLoad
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

		public static event Handler OnServerStarted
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

		public static event Handler OnPreServerStopped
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

		public static event Handler OnServerStopped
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

		public static event Handler OnHostStarted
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

		public static event Handler OnHostStopped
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

		public static event Handler OnNetCleanup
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

		public static event Handler OnReadyUpdate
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

		public static event Handler OnConnectFailed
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

		public static void FlushAllEvents()
		{
		}

		private void Start()
		{
		}

		public void DisconnectSelf()
		{
		}

		public void ForceDisconnectSelf()
		{
		}

		public void LaunchClient(string IP, int port)
		{
		}

		public void LaunchServer(ServerConfig config = null)
		{
		}

		public void LaunchHost()
		{
		}

		private void RegisterLocalHostMember()
		{
		}

		public void ServerChangeScene(string sceneName)
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForSceneChangeComplete_003Ed__74))]
		private IEnumerator WaitForSceneChangeComplete()
		{
			return null;
		}

		public void LaunchLocalClient()
		{
		}

		public void OnClientSceneChanged(NetworkConnection conn)
		{
		}

		public void OnStopClient()
		{
		}

		public void OnStopServer()
		{
		}

		public void OnClientConnect(NetworkConnection conn)
		{
		}

		public void OnClientDisconnect(NetworkConnection conn)
		{
		}

		public void OnServerConnect(NetworkConnection conn)
		{
		}

		public void OnServerDisconnect(NetworkConnection conn)
		{
		}

		public void OnServerReady(NetworkConnection conn)
		{
		}
	}
}
