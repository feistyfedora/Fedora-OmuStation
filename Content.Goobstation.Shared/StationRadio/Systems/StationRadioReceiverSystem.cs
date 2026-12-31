using Content.Goobstation.Shared.StationRadio.Components;
using Content.Goobstation.Shared.StationRadio.Events;
using Content.Shared.Interaction;
using Content.Shared.Power;
using Content.Shared.Power.EntitySystems;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Audio.Components;

namespace Content.Goobstation.Shared.StationRadio.Systems;

public sealed class StationRadioReceiverSystem : EntitySystem
{
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly SharedPowerReceiverSystem _power = default!;
    [Dependency] private readonly IEntityManager _entMan = default!;
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<StationRadioReceiverComponent, StationRadioMediaPlayedEvent>(OnMediaPlayed);
        SubscribeLocalEvent<StationRadioReceiverComponent, StationRadioMediaStoppedEvent>(OnMediaStopped);
        SubscribeLocalEvent<StationRadioReceiverComponent, ActivateInWorldEvent>(OnRadioToggle);
        SubscribeLocalEvent<StationRadioReceiverComponent, PowerChangedEvent>(OnPowerChanged);
    }

    private void OnPowerChanged(EntityUid uid, StationRadioReceiverComponent comp, PowerChangedEvent args)
    {
        if(comp.SoundEntity != null && args.Powered)
            AudioUpdate(uid, comp, comp.Active ? comp.VinylVolume : 0f);//omu
        else if(comp.SoundEntity != null)
            AudioUpdate(uid, comp, 0);
    }

    private void OnRadioToggle(EntityUid uid, StationRadioReceiverComponent comp, ActivateInWorldEvent args)
    {
        comp.Active = !comp.Active;
        if (comp.SoundEntity != null && _power.IsPowered(uid))
            AudioUpdate(uid, comp, comp.Active ? comp.VinylVolume : 0f);//omu
    }

    private void OnMediaPlayed(EntityUid uid, StationRadioReceiverComponent comp, StationRadioMediaPlayedEvent args)
    {
        //var audio = _audio.PlayPredicted(args.MediaPlayed, uid, uid, comp.DefaultParams);
        //if (audio != null && _power.IsPowered(uid) && comp.Active)
        //{
        //    comp.SoundEntity = audio.Value.Entity;
        //    comp.VinylVolume = args.Volume;                 //omu
        //    AudioUpdate(uid, comp, args.Volume);  //omu
        //}
        //else if (audio != null && !_power.IsPowered(uid) || !comp.Active && audio != null)
        //{
        //    comp.SoundEntity = audio.Value.Entity;
        //    AudioUpdate(uid, comp, 0);
        //}
        RaiseNetworkEvent(new StationRadioLocalPlayEvent(args.MediaPlayed));
    }

    private void OnMediaStopped(EntityUid uid, StationRadioReceiverComponent comp, StationRadioMediaStoppedEvent args)
    {
        //if (comp.SoundEntity == null)
        //    return;

        //comp.SoundEntity = _audio.Stop(comp.SoundEntity);
        RaiseNetworkEvent(new StationRadioLocalStopEvent());
    }

    private void AudioUpdate(EntityUid uid, StationRadioReceiverComponent comp, float volume)
    {
        if (comp.SoundEntity == null)
            return;

        if (!_entMan.TryGetComponent<AudioComponent>(comp.SoundEntity, out var audioComp))
            return;

        //_audio.SetGain(comp.SoundEntity, volume); //omu
        var netEnt = GetNetEntity(comp.SoundEntity.Value);
        RaiseNetworkEvent(new StationRadioLocalAudioChangeEvent(netEnt));
        // Station Radio Dirty
        Dirty(uid, comp);
        // Audio Comp Dirty
        Dirty(comp.SoundEntity.Value, audioComp);
    }
}
