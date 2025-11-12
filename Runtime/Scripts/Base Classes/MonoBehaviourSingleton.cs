using UnityEngine;

namespace Template.BaseClasses
{
    public class MonoBehaviourSingleton<T> : MonoBehaviour where T : Component
    {
        private static T instance;

        public static T Get()
        {
            return instance;
        }

        public virtual void Awake()
        {
            if (instance == null)
            {
                instance = this as T;
                DontDestroyOnLoad(instance);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public virtual void OnDestroy()
        {
            if (instance != null)
            {
                Debug.Log(instance.name + " was destroyed successfully");
            }
        }
    }
}