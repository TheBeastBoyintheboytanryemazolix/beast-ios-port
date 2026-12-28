using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Costumes;
using Femur;
using UnityEngine;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace GB.DebugTools
{
	public class GBDebugMap : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass45_0
		{
			public bool booted;

			internal void _003CStart_003Eb__3()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CStart_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBDebugMap _003C_003E4__this;

			private _003C_003Ec__DisplayClass45_0 _003C_003E8__1;

			private Scene _003CdebugScene_003E5__2;

			private float _003Cstarted_003E5__3;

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
			public _003CStart_003Ed__45(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CLoadExternalMap_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBDebugMap _003C_003E4__this;

			private string _003CcatalogPath_003E5__2;

			private AsyncOperationHandle<IResourceLocator> _003Ccatalog_003E5__3;

			private AsyncOperationHandle<SceneInstance> _003Cload_003E5__4;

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
			public _003CLoadExternalMap_003Ed__48(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CAttachCamera_003Ed__52 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Actor actor;

			public GBDebugMap _003C_003E4__this;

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
			public _003CAttachCamera_003Ed__52(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CDressZombi_003Ed__55 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GBDebugMap _003C_003E4__this;

			public Actor actor;

			public CostumeSaveEntry costume;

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
			public _003CDressZombi_003Ed__55(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CDress_003Ed__58 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Actor actor;

			public CostumeSaveEntry costume;

			public ColorObject colour;

			public GBDebugMap _003C_003E4__this;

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
			public _003CDress_003Ed__58(int _003C_003E1__state)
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

		private const string BootScenePath = "Assets/Stages/_Setup/_bootScene.unity";

		public Transform playerSpawn;

		public Transform[] aiSpawns;

		public GBDebugCamera debugCamera;

		[Header("Mapa externo (opcional)")]
		public string externalCatalog;

		public string externalSceneKey;

		[Header("IA")]
		public int aiGang;

		public int aiPerClick;

		public float respawnDelay;

		private readonly List<Actor> _ai;

		private Actor _player;

		private string _status;

		private bool _ready;

		private float _playerDeadTime;

		private int _tab;

		private Vector2 _scroll;

		private Vector2 _aiScroll;

		private string _search;

		private List<CostumeSaveEntry> _presets;

		private List<ColorObject> _colours;

		private CostumeSaveEntry _playerCostume;

		private ColorObject _playerColour;

		private int _aiCostumeMode;

		private CostumeSaveEntry _aiCostume;

		private Rect _window;

		private AudioListener _sharedListener;

		private readonly List<GameObject> _deferredRoots;

		private Scene _externalScene;

		private Color? _pielEspecial;

		private Color _trajeEspecial;

		public static bool MenuOpen { get; private set; }

		public static GBDebugMap Instance { get; private set; }

		public Actor Player => null;

		public IReadOnlyList<Actor> AIActors => null;

		public bool Ready => false;

		private void Awake()
		{
		}

		private void AdoptCamera()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDestroy()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__45))]
		private IEnumerator Start()
		{
			return null;
		}

		private void Update()
		{
		}

		[IteratorStateMachine(typeof(_003CLoadExternalMap_003Ed__48))]
		private IEnumerator LoadExternalMap()
		{
			return null;
		}

		private void UseExternalSpawns()
		{
		}

		private Actor CreateActor(Vector3 position, Quaternion rotation, bool ai)
		{
			return null;
		}

		public void SpawnPlayer()
		{
		}

		[IteratorStateMachine(typeof(_003CAttachCamera_003Ed__52))]
		private IEnumerator AttachCamera(Actor actor)
		{
			return null;
		}

		public void SpawnAI(int count)
		{
		}

		public Actor SpawnZombiPrueba()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CDressZombi_003Ed__55))]
		private IEnumerator DressZombi(Actor actor, CostumeSaveEntry costume)
		{
			return null;
		}

		public void RemoveAI(Actor actor)
		{
		}

		public void RemoveAllAI()
		{
		}

		[IteratorStateMachine(typeof(_003CDress_003Ed__58))]
		private IEnumerator Dress(Actor actor, CostumeSaveEntry costume, ColorObject colour)
		{
			return null;
		}

		private void OnGUI()
		{
		}

		private void DrawWindow(int id)
		{
		}

		private void DrawCostumeTab()
		{
		}

		private void ApplyPlayerLook()
		{
		}

		private void DrawCameraTab()
		{
		}

		private void DrawAITab()
		{
		}

		private void DrawSceneTab()
		{
		}

		private static float Slider(string label, float value, float min, float max)
		{
			return 0f;
		}
	}
}
