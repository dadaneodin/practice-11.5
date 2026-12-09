using UnityEngine;

namespace WildBall.Inputs 
{
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerInput : MonoBehaviour
    {
        [Header("Настройки управления")]
        [Tooltip("Максимальное смещение пальца/мыши в пикселях для полной силы")]
        [SerializeField] private float maxDragDistance = 150f;

        private Vector3 movement;
        private PlayerMovement playerMnt;
        private Vector2 startTouchPos;
        private bool isDragging = false;

        private void Awake()
        {
            playerMnt = GetComponent<PlayerMovement>();
        }

        void Update()
        {
            // 1. Управление пальцем (на телефоне и во вкладке Simulator)
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    startTouchPos = touch.position;
                    isDragging = true;
                    movement = Vector3.zero;
                }
                else if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                {
                    if (isDragging)
                    {
                        Vector2 delta = touch.position - startTouchPos;
                        Vector2 clampedDelta = Vector2.ClampMagnitude(delta / maxDragDistance, 1f);
                        movement = new Vector3(clampedDelta.x, 0f, clampedDelta.y);
                    }
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    isDragging = false;
                    movement = Vector3.zero;
                }
            }
            // 2. Тестирование мышкой на ПК (в обычном окне Game)
            else if (Input.GetMouseButtonDown(0))
            {
                startTouchPos = Input.mousePosition;
                isDragging = true;
                movement = Vector3.zero;
            }
            else if (Input.GetMouseButton(0) && isDragging)
            {
                Vector2 delta = (Vector2)Input.mousePosition - startTouchPos;
                Vector2 clampedDelta = Vector2.ClampMagnitude(delta / maxDragDistance, 1f);
                movement = new Vector3(clampedDelta.x, 0f, clampedDelta.y);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                isDragging = false;
                movement = Vector3.zero;
            }
            else
            {
                movement = Vector3.zero;
            }
        }

        private void FixedUpdate()
        {
            playerMnt.MoveCharacter(movement);
        }
    }   
}

