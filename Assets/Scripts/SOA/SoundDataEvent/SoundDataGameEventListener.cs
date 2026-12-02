using System;
using UnityEngine.Events;
[Serializable]
public class SoundDataUnityEvent : UnityEvent<SoundData> { }
public class SoundDataGameEventListener : GameEventListener<SoundData, SoundDataGameEvent, SoundDataUnityEvent> { }
