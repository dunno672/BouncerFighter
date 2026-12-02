using UnityEngine;

/// <summary>
/// Event truyền một số nguyên (ví dụ: điểm cộng, sát thương nhận vào).
/// Tạo asset: Create -> Events -> SoundData Game Event.
/// Tên file phải trùng tên class (SoundDataGameEvent.cs).
/// </summary>
[CreateAssetMenu(menuName = "Events/Sound Data Game Event", fileName = "NewSoundDataGameEvent")]
public class SoundDataGameEvent : GameEvent<SoundData> { }
