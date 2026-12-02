using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Gắn lên một GameObject để lắng nghe một GameEvent.
/// Khi event được Raise(), các hàm trong Response sẽ chạy (nối trong Inspector).
/// </summary>
public class GameEventListener : MonoBehaviour
{
    [SerializeField] private GameEvent gameEvent;
    [SerializeField] private UnityEvent response;

    private void OnEnable()
    {
        if (gameEvent == null)
        {
            Debug.LogError($"[{nameof(GameEventListener)}] Chưa gán GameEvent trên '{name}'.", this);
            return;
        }

        gameEvent.RegisterListener(this);
    }

    private void OnDisable()
    {
        if (gameEvent != null)
            gameEvent.UnregisterListener(this);
    }

    /// <summary>
    /// Được GameEvent gọi. Phải là public vì GameEvent là class khác.
    /// </summary>
    public void OnEventRaised()
    {
        response.Invoke();
    }
}
