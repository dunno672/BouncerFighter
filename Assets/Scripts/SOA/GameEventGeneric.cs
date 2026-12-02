using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Interface cho bên nghe event có tham số kiểu T.
/// </summary>
public interface IGameEventListener<T>
{
    void OnEventRaised(T value);
}

/// <summary>
/// Event dạng asset có truyền tham số kiểu T.
/// Class này là abstract + generic nên Unity không tạo asset trực tiếp được.
/// Hãy tạo class con cụ thể, ví dụ: IntGameEvent : GameEvent&lt;int&gt;.
/// </summary>
public abstract class GameEvent<T> : ScriptableObject
{
    // private + không serialize: chỉ tồn tại lúc chạy, không lưu vào asset.
    private readonly List<IGameEventListener<T>> listeners = new List<IGameEventListener<T>>();

    /// <summary>Phát sự kiện kèm giá trị tới tất cả listener đang đăng ký.</summary>
    public void Raise(T value)
    {
        // Duyệt ngược để an toàn khi listener tự hủy đăng ký trong lúc xử lý.
        for (int i = listeners.Count - 1; i >= 0; i--)
        {
            if (i >= listeners.Count) continue;
            listeners[i].OnEventRaised(value);
        }
    }

    public void RegisterListener(IGameEventListener<T> listener)
    {
        if (listener == null) return;

        if (!listeners.Contains(listener))
            listeners.Add(listener);
    }

    public void UnregisterListener(IGameEventListener<T> listener)
    {
        listeners.Remove(listener);
    }

    // Cần thiết nếu bạn tắt Domain Reload trong Enter Play Mode Options.
    private void OnDisable()
    {
        listeners.Clear();
    }
}
