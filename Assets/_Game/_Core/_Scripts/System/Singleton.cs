using UnityEngine;

namespace HBCore
{
    public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        [SerializeField] private bool isDontDestroyOnLoad = true;
        public static bool IsExistInstance => _instance is not null;

        private static T _instance;

        public static T Ins
        {
            get
            {
                if (_instance is not null) return _instance;
                _instance = FindAnyObjectByType<T>(FindObjectsInactive.Include);
                return _instance;
            }
        }

        protected virtual void Awake()
        {
            if (_instance is null)
            {
                _instance = this as T;
                if (isDontDestroyOnLoad)
                {
                    DontDestroyOnLoad(gameObject);
                }
                OnAwakeEvent();
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }

        protected virtual void OnDestroy()
        {
            if (this == _instance)
            {
                _instance = null;
            }

            OnDestroyEvent();
        }

        protected virtual void OnAwakeEvent() { }
        protected virtual void OnDestroyEvent() { }
    }
}