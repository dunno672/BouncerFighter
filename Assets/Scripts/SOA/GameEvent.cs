using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Event dạng asset (ScriptableObject).
/// Bên phát gọi Raise(), các GameEventListener đang đăng ký sẽ nhận được thông báo.
/// Tạo asset: Project -> chuột phải -> Create -> Events -> Game Event.
/// </summary>
[CreateAssetMenu(menuName = "Events/Game Event", fileName = "NewGameEvent")]
public class GameEvent : ScriptableObject
{
    // private + không serialize: danh sách chỉ tồn tại lúc chạy,
    // không bị lưu vào file asset (tránh Missing reference và git diff thừa).
    private readonly List<GameEventListener> listeners = new List<GameEventListener>();

    /// <summary>Phát sự kiện tới tất cả listener đang đăng ký.</summary>
    public void Raise()
    {
        // Duyệt ngược để an toàn khi listener tự hủy đăng ký trong lúc xử lý.
        for (int i = listeners.Count - 1; i >= 0; i--)
        {
            // Phòng trường hợp listener bị hủy và danh sách ngắn đi trong lúc duyệt.
            if (i >= listeners.Count) continue;

            if (listeners[i] != null)
                listeners[i].OnEventRaised();
        }
    }

    public void RegisterListener(GameEventListener listener)
    {
        if (listener == null) return;

        if (!listeners.Contains(listener))
            listeners.Add(listener);
    }

    public void UnregisterListener(GameEventListener listener)
    {
        listeners.Remove(listener);
    }

    // Dọn danh sách khi asset bị tắt/nạp lại.
    // Cần thiết nếu bạn tắt Domain Reload trong Enter Play Mode Options.
    private void OnDisable()
    {
        listeners.Clear();
    }
}
