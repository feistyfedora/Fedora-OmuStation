using Content.Goobstation.Shared.StationRadio.Components;
using Content.Goobstation.Shared.StationRadio.Events;
using Content.Goobstation.Shared.StationRadio.Systems;
using Content.Omu.Common.CCVar;
using Content.Shared.Actions.Components;
using Content.Shared.Interaction;
using Content.Shared.Power;
using Content.Shared.Power.EntitySystems;
using Robust.Shared.Audio.Components;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Configuration;


namespace Content.Goobstation.Client._Omu.StationRadio.Systems;

public sealed class StationRadioAudioSystem : EntitySystem
{
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly IConfigurationManager _cfgMan = default!;
    [Dependency] private readonly IEntityManager _entMan = default!;
    [Dependency] private readonly SharedPowerReceiverSystem _power = default!;

    // Omustation - volume controller for station radio
    private float _volume = 0f;

    public override void Initialize()
    {
        base.Initialize();

        _cfgMan.OnValueChanged(OmuCVars.StationRadioVolume, StationRadioCVarChanged);
        SubscribeNetworkEvent<StationRadioLocalAudioChangeEvent>(OnAudioChange);
        SubscribeNetworkEvent<StationRadioLocalPlayEvent>(OnAudioPlay);
        SubscribeNetworkEvent<StationRadioLocalStopEvent>(OnAudioStop);

        SubscribeLocalEvent<StationRadioReceiverComponent, AfterAutoHandleStateEvent>(OnStationRadioReceiverAutoHandleState);

        // Initialize the volume based on the current CVar value
        _volume = _cfgMan.GetCVar(OmuCVars.StationRadioVolume);
    }

    private void StationRadioCVarChanged(float obj)
    {
        _volume = obj;

        var query = EntityQueryEnumerator<StationRadioReceiverComponent>();
        while (query.MoveNext(out var receiver, out var receiverComponent))
        {
            if (receiverComponent.SoundEntity.HasValue)
            {
                _audio.SetGain(receiverComponent.SoundEntity, _volume);
            }
        }
    }

    private void OnAudioChange(StationRadioLocalAudioChangeEvent args)
    {
        //var localEnt = GetEntity(args.SoundEntity);
        // Save Info to Client Comp
        var query = EntityQueryEnumerator<StationRadioReceiverComponent>();
        while (query.MoveNext(out var receiver, out var receiverComponent))
        {
            //receiverComponent.SoundEntity = localEnt;
            _audio.SetVolume(receiverComponent.SoundEntity, _volume);
        }
    }

    private void OnAudioPlay(StationRadioLocalPlayEvent args)
    {
        var query = EntityQueryEnumerator<StationRadioReceiverComponent>();
        while (query.MoveNext(out var receiver, out var receiverComponent))
        {
            var audio = _audio.PlayLocal(args.SoundEntity, receiver, receiver, receiverComponent.DefaultParams);
            if (audio == null)
                return;

            receiverComponent.SoundEntity = audio.Value.Entity;

            if (_power.IsPowered(receiver) && receiverComponent.Active)
            {
                receiverComponent.SoundEntity = audio.Value.Entity;
                _audio.SetVolume(receiverComponent.SoundEntity, _volume);
            }
            else if (!_power.IsPowered(receiver) || !receiverComponent.Active && audio != null)
            {
                _audio.SetVolume(receiverComponent.SoundEntity, 0);
            }
        }
    }
    private void OnAudioStop(StationRadioLocalStopEvent args)
    {
        var query = EntityQueryEnumerator<StationRadioReceiverComponent>();
        while (query.MoveNext(out var receiver, out var receiverComponent))
        {
            _audio.Stop(receiverComponent.SoundEntity);
        }
    }

    private void OnStationRadioReceiverAutoHandleState(Entity<StationRadioReceiverComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        _audio.SetVolume(ent.Comp.SoundEntity, _volume);
    }
}
