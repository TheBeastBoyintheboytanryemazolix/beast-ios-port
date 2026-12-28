using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Bootstrap
{
	public abstract class Bootstrapper : MonoBehaviour
	{
		public bool BootstrapOnSceneChange;

		public void Awake()
		{
			if (!BootstrapOnSceneChange)
			{
				Bootstrap();
			}
		}

		private void OnEnable()
		{
			if (BootstrapOnSceneChange)
			{
				SceneManager.sceneLoaded += SceneManager_sceneLoaded;
			}
		}

		private void OnDisable()
		{
			SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
		}

		public void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
		{
			if (BootstrapOnSceneChange && isActiveAndEnabled)
			{
				Bootstrap();
			}
		}

		protected abstract void Bootstrap();

		protected T Bootstrap<T>(GameObject go, bool reverse = false) where T : MonoBehaviour
		{
			if (go == null) return null;
			T[] components = go.GetComponents<T>();
			if (components == null || components.Length == 0) return null;

			T first = null;
			if (reverse)
			{
				for (int i = components.Length - 1; i >= 0; i--)
				{
					T component = components[i];
					if (component == null) continue;
					if (first == null) first = component;
					if (component is Bootstrapper bootstrapper && bootstrapper != this) bootstrapper.Bootstrap();
				}
			}
			else
			{
				for (int i = 0; i < components.Length; i++)
				{
					T component = components[i];
					if (component == null) continue;
					if (first == null) first = component;
					if (component is Bootstrapper bootstrapper) bootstrapper.Bootstrap();
				}
			}
			return first;
		}

		protected void Unbootstrap<T>(GameObject go) where T : MonoBehaviour
		{
			if (go == null) return;
			T[] components = go.GetComponents<T>();
			for (int i = components.Length - 1; i >= 0; i--)
			{
				Component component = components[i];
				if (component == null || IsRequiredByOthers(component)) continue;
				if (component is Behaviour behaviour) behaviour.enabled = false;
			}
		}

		private static bool IsRequiredByOthers(Component target)
		{
			if (target == null) return false;
			Component[] components = target.GetComponents<Component>();
			for (int i = 0; i < components.Length; i++)
			{
				Component component = components[i];
				if (component == null || component == target) continue;
				object[] attributes = component.GetType().GetCustomAttributes(typeof(RequireComponent), true);
				for (int a = 0; a < attributes.Length; a++)
				{
					RequireComponent required = attributes[a] as RequireComponent;
					if (required == null) continue;
					Type type = target.GetType();
					if (required.m_Type0 == type || required.m_Type1 == type || required.m_Type2 == type)
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
