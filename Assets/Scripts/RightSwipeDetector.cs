using UnityEngine;

public class RightSwipeDetector : MonoBehaviour
{
    private Vector2 startTouchPosition;
    private float previousX;
    private bool isSwiping = false;
    private bool swipeRecognized = false;

    // Настройки из ТЗ
    private const float MinSwipeDistanceX = 100f;
    private const float MaxDeviationY = 50f;

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    // Фиксируем начало касания
                    startTouchPosition = touch.position;
                    previousX = touch.position.x;
                    isSwiping = true;
                    swipeRecognized = false;
                    break;

                case TouchPhase.Moved:
                    if (!isSwiping) return;

                    float currentX = touch.position.x;
                    float deltaXFromPrev = currentX - previousX;

                    // Повышенная сложность: если направление по X изменилось на движение влево,
                    // сбрасываем точку начала свайпа в текущую позицию
                    if (deltaXFromPrev < 0)
                    {
                        startTouchPosition = touch.position;
                        swipeRecognized = false;
                    }

                    previousX = currentX;

                    // Проверяем условия свайпа вправо (можно проверять и в Ended, 
                    // но проверка в Moved позволяет сработать сразу при достижении порога)
                    CheckSwipe(touch.position);
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (isSwiping && !swipeRecognized)
                    {
                        CheckSwipe(touch.position);
                    }
                    isSwiping = false;
                    break;
            }
        }
    }

    private void CheckSwipe(Vector2 currentPosition)
    {
        if (swipeRecognized) return;

        float totalDeltaX = currentPosition.x - startTouchPosition.x;
        float totalDeltaY = Mathf.Abs(currentPosition.y - startTouchPosition.y);

        // Длина по X >= 100, смещение по Y <= 50, движение строго вправо (totalDeltaX > 0)
        if (totalDeltaX >= MinSwipeDistanceX && totalDeltaY <= MaxDeviationY)
        {
            Debug.Log("Свайп вправо");
            swipeRecognized = true;
        }
    }
}

