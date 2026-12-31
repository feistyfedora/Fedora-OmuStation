using Robust.Shared.Audio;
using Robust.Shared.Audio.Components;
using Robust.Shared.Serialization;

namespace Content.Goobstation.Shared.StationRadio.Events;

[Serializable, NetSerializable]
public sealed class StationRadioLocalAudioChangeEvent(NetEntity entity) : EntityEventArgs
{
    public NetEntity SoundEntity = entity;
}

[Serializable, NetSerializable]
public sealed class StationRadioLocalPlayEvent(SoundSpecifier entity) : EntityEventArgs
{
    public SoundSpecifier SoundEntity = entity;
}

[Serializable, NetSerializable]
public sealed class StationRadioLocalStopEvent() : EntityEventArgs
{
}
