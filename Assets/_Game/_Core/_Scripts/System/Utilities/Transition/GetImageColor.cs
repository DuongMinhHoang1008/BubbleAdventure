using System;
using UnityEngine;
using UnityEngine.UI;

namespace Costopia.Gameplay
{
    public class GetImageColor : MonoBehaviour
    {
        [SerializeField] private Image source;
        [SerializeField] private Image target;

        private void Start()
        {
            if (source != null && target != null)
            {
                target.color = source.color;
            }
        }
    }
}