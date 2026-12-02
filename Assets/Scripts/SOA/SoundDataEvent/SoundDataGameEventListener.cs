using System;
using UnityEngine.Events;

/// <summary>
/// UnityEvent cụ thể cho SoundData, để Unity hiển thị được trong Inspector.
/// </summary>
[Serializable]
public class SoundDataUnityEvent : UnityEvent<SoundData> { }

/// <summary>
/// Gắn lên GameObject để lắng nghe một SoundDataGameEvent.
/// Tên file phải trùng tên class (SoundDataGameEventListener.cs).
/// </summary>
public class SoundDataGameEventListener : GameEventListener<SoundData, SoundDataGameEvent, SoundDataUnityEvent> { }
