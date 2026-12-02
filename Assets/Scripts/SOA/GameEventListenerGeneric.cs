using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Lớp nền cho listener có tham số.
/// T   : kiểu dữ liệu truyền theo event (int, float, Card...).
/// TEvent    : asset event cụ thể (IntGameEvent...).
/// TResponse : UnityEvent cụ thể (IntUnityEvent...).
///
/// Vì Unity không hiển thị UnityEvent&lt;T&gt; generic trong Inspector,
/// bạn phải tạo class con cụ thể cho mỗi kiểu (xem IntGameEventListener.cs).
/// </summary>
public abstract class GameEventListener<T, TEvent, TResponse> : MonoBehaviour, IGameEventListener<T>
    where TEvent : GameEvent<T>
    where TResponse : UnityEvent<T>
{
    [Tooltip("Event asset cần lắng nghe.")]
    [SerializeField] private TEvent gameEvent;

    [Tooltip("Những việc sẽ chạy khi event được phát. Hàm nhận tham số T.")]
    [SerializeField] private TResponse response;

    private void OnEnable()
    {
        if (gameEvent == null)
        {
            Debug.LogError($"[{GetType().Name}] Chưa gán GameEvent trên '{name}'.", this);
            return;
        }

        gameEvent.RegisterListener(this);
    }

    private void OnDisable()
    {
        if (gameEvent != null)
            gameEvent.UnregisterListener(this);
    }

    /// <summary>Được GameEvent gọi. Phải là public vì là class khác gọi.</summary>
    public void OnEventRaised(T value)
    {
        response?.Invoke(value);
    }
}
