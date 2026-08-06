using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DMH.Gameplay
{
    public class Ball : MonoBehaviour
    {
        [SerializeField] float dragForce = 200f;
        [SerializeField] float interactionRadius = 1f;
        [SerializeField] float maxDurability = 100f;
        [SerializeField] Rigidbody2D rb;
        [SerializeField] SpriteRenderer spriteRenderer;

        float currentDurability;

        bool isDragging = false;

        Vector2 direction;

        private void Start()
        {
            currentDurability = maxDurability;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (IsMouseOver())
                {
                    isDragging = true;
                }
            }
            else if (Input.GetMouseButton(0) && isDragging)
            {
                direction = ((Vector2)transform.position - GetMousePos()).normalized;

            }
            else if (Input.GetMouseButtonUp(0) && isDragging)
            {
                isDragging = false;
                GetComponent<Rigidbody2D>().AddForce(direction * dragForce);
            }
        }

        bool IsMouseOver()
        {
            float distance = Vector2.Distance(GetMousePos(), transform.position);

            return distance < interactionRadius;
        }

        Vector2 GetMousePos()
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            return mousePos;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            currentDurability -= 10f;
            spriteRenderer.color = new Color(1f, 1f, 1f, currentDurability / maxDurability);
            if (currentDurability <= 0.1f)
            {
                Debug.Log("Ball is destroyed");
                rb.velocity = Vector2.zero;
                gameObject.SetActive(false);
            }
        }

        private void OnValidate()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
        }
    }
}

