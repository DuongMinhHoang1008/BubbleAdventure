using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Utilities.Transition
{
    public class SceneChangeMaskFixer : MonoBehaviour
    {
        [SerializeField] private bool forceUpdateOnAwake;
        private Mask _mask;
        private Canvas _rootCanvas;

        private void Awake()
        {
            _mask = GetComponent<Mask>();
            _rootCanvas = GetComponentInParent<Canvas>();

            if (_mask != null)
                SceneManager.sceneLoaded += OnSceneLoaded;
            if (forceUpdateOnAwake)
            {
                UpdateMask();
            }
        }

        private void Start()
        {
            if (forceUpdateOnAwake)
            {
                UpdateMask();
            }
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;

            UpdateMask();
            if (gameObject.activeInHierarchy)
            {
                this.WaitFrames(UpdateMask, 1);
            }
        }

        private void UpdateMask()
        {
            // Force UNITY to rebuild the entire UI hierarchy
            Canvas.ForceUpdateCanvases();

            _mask.enabled = false;
            Canvas.ForceUpdateCanvases();

            _mask.enabled = true;
            Canvas.ForceUpdateCanvases();
        }
    }
}