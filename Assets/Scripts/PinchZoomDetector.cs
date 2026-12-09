using UnityEngine;

public class PinchZoomDetector : MonoBehaviour
{
    [Header("Настройки для теста в Device Simulator")]
    [Tooltip("Включите, если тестируете одним курсором в Device Simulator")]
    public bool useSimulatedSecondTouch = false;
    public Vector2 secondTouchPos = new Vector2(150f, 150f);

    private float initialDistance;
    private Vector2 prevPos1;
    private Vector2 prevPos2;
    private bool isPinching = false;
    private bool zoomRecognized = false;

    void Update()
    {
        // Режим имитации второго касания (для Device Simulator без мультитача)
        if (useSimulatedSecondTouch)
        {
            HandleSimulatedPinch();
            return;
        }

        // Стандартный режим с двумя реальными касаниями
        if (Input.touchCount == 2)
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);

            if (touch1.phase == TouchPhase.Began || touch2.phase == TouchPhase.Began)
            {
                StartPinch(touch1.position, touch2.position);
            }
            else if (touch1.phase == TouchPhase.Moved || touch2.phase == TouchPhase.Moved)
            {
                UpdatePinch(touch1.position, touch2.position);
            }
            else if (touch1.phase == TouchPhase.Ended || touch2.phase == TouchPhase.Ended ||
                     touch1.phase == TouchPhase.Canceled || touch2.phase == TouchPhase.Canceled)
            {
                isPinching = false;
            }
        }
        else
        {
            isPinching = false;
        }
    }

    private void HandleSimulatedPinch()
    {
        if (Input.touchCount == 1)
        {
            Touch touch1 = Input.GetTouch(0);

            if (touch1.phase == TouchPhase.Began)
            {
                StartPinch(touch1.position, secondTouchPos);
            }
            else if (touch1.phase == TouchPhase.Moved)
            {
                UpdatePinch(touch1.position, secondTouchPos);
            }
            else if (touch1.phase == TouchPhase.Ended || touch1.phase == TouchPhase.Canceled)
            {
                isPinching = false;
            }
        }
        else
        {
            isPinching = false;
        }
    }

    private void StartPinch(Vector2 pos1, Vector2 pos2)
    {
        initialDistance = Vector3.Distance(pos1, pos2);
        prevPos1 = pos1;
        prevPos2 = pos2;
        isPinching = true;
        zoomRecognized = false;
    }

    private void UpdatePinch(Vector2 pos1, Vector2 pos2)
    {
        if (!isPinching || zoomRecognized || initialDistance <= 0f) return;

        float currentDistance = Vector3.Distance(pos1, pos2);

        // 1. Проверка увеличения расстояния минимум на 10% от начального
        bool isDistanceIncreasedBy10Percent = currentDistance >= initialDistance * 1.10f;

        // 2. Проверка разнонаправленности движения (скалярное произведение векторов смещения <= 0)
        // Если оба пальца движутся в одном направлении (например, оба в левый нижний угол), 
        // Vector2.Dot будет больше 0.
        Vector2 moveDir1 = pos1 - prevPos1;
        Vector2 moveDir2 = pos2 - prevPos2;
        
        // При имитации второго пальца его смещение равно нулю, поэтому условие выполнится корректно
        bool areDirectionsOpposite = Vector2.Dot(moveDir1, moveDir2) <= 0f;

        if (isDistanceIncreasedBy10Percent && areDirectionsOpposite)
        {
            Debug.Log("Жест увеличение");
            zoomRecognized = true;
        }

        prevPos1 = pos1;
        prevPos2 = pos2;
    }
}

