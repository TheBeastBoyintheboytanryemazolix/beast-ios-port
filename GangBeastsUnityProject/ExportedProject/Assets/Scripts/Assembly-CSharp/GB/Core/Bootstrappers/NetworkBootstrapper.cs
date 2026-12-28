using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Bootstrap;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GB.Core.Bootstrappers
{
	public class NetworkBootstrapper : Bootstrapper
	{
		private sealed class _003CDelayClientBoot_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float seconds;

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
			public _003CDelayClientBoot_003Ed__25(int _003C_003E1__state)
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
				return false;
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CDelayClientBoot_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float seconds;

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
			public _003CDelayClientBoot_003Ed__26(int _003C_003E1__state)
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

		public static string MATCHMAKER_PROXY_ADDRESS;

		public static bool IsDedicatedServer;

		public static bool IsOfficialServer;

		public bool AutoRunServer;

		public bool IsDevServer;

		private bool _autoLaunched;

		public bool DedicatedServerBuild;

		public bool OfficialServer;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			MATCHMAKER_PROXY_ADDRESS = null;
			IsDedicatedServer = false;
			IsOfficialServer = false;
		}

		public void Update()
		{
			if (AutoRunServer && !_autoLaunched)
			{
				_autoLaunched = true;
				StartCoroutine(DelayClientBoot(0.1f));
			}
		}

		protected override void Bootstrap()
		{
			IsDedicatedServer = DedicatedServerBuild;
			IsOfficialServer = OfficialServer;
			if (DedicatedServerBuild)
			{
				BootstrapServerPreLoad();
				BootstrapServer();
			}
			else
			{
				BootstrapClient();
				BootstrapLocalClient();
			}
		}

		private void OnClientStarted() { BootstrapClient(); }

		private void OnClientStopped() { Unbootstrap<Bootstrapper>(gameObject); }

		private void OnServerStarted() { BootstrapServer(); }

		private void OnServerStopped() { Unbootstrap<Bootstrapper>(gameObject); }

		private void OnHostStarted() { BootstrapHost(); }

		private void OnHostStopped() { Unbootstrap<Bootstrapper>(gameObject); }

		private void OnLocalClientStarted() { BootstrapLocalClient(); }

		private void OnLocalClientStopped() { Unbootstrap<Bootstrapper>(gameObject); }

		private void OnNetModelResetBegan() { Unbootstrap<Bootstrapper>(gameObject); }

		private void OnNetModelResetComplete() { BootstrapClient(); BootstrapLocalClient(); }

		private void OnServerPreLoad() { BootstrapServerPreLoad(); }

		private void BootstrapClient(bool reverse = false) { Bootstrap<Bootstrapper>(gameObject, reverse); }

		private void BootstrapLocalClient(bool reverse = false) { Bootstrap<Bootstrapper>(gameObject, reverse); }

		private void BootstrapServerPreLoad(bool reverse = false) { }

		private void BootstrapServer(bool reverse = false) { Bootstrap<Bootstrapper>(gameObject, reverse); }

		private void BootstrapHost(bool reverse = false) { Bootstrap<Bootstrapper>(gameObject, reverse); }

		private IEnumerator DelayClientBoot(float seconds)
		{
			yield return new WaitForSeconds(seconds);
			BootstrapClient();
			BootstrapLocalClient();
		}
	}
}
