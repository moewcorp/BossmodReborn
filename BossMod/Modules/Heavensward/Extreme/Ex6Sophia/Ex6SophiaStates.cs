namespace BossMod.Heavensward.Extreme.Ex6Sophia;

sealed class Ex6SophiaStates : StateMachineBuilder
{
    public Ex6SophiaStates(BossModule module) : base(module)
    {
        SimplePhase(0u, Phase1, "小怪前（至 83%）")
            .ActivateOnEnter<OnrushPrediction>()
            .ActivateOnEnter<LightDewPrediction>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || !Module.PrimaryActor.IsTargetable;
        SimplePhase(1u, Phase2, "小怪与后续机制（至 75%）")
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.PrimaryActor.CastInfo?.Action.ID ?? 0u) == (uint)AID.ThunderCone;
        SimplePhase(2u, Phase3, "可跳过的机制（至 68%）")
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || Module.Enemies((uint)OID.AionTeleos).Count != 0;
        DeathPhase(3u, Phase4);
    }

    private void Phase1(uint id)
    {
        ThunderCone(id, 8.2f);
        Gnosis(id + 0x10000u, 7.4f);
        ArmsOfWisdom(id + 0x18000u, 14.3f);
        Execute(id + 0x20000u, 19.3f);
        ArmsOfWisdom(id + 0x30000u, 6.2f);
        SimpleState(id + 0x40000u, 15.4f, "小怪阶段（83% 提前转阶段）");
    }

    private void Phase2(uint id)
    {
        CloudyHeavensScalesOfWisdom(id, 0.1f);
        Proximity(id + 0x10000u, 5.2f);
        ThunderDonutAero(id + 0x20000u, 1.5f);
        Quasar(id + 0x30000u, 3.2f);
        Cintamani(id + 0x40000u, 4.7f, false);
        ArmsOfWisdom(id + 0x50000u, 2.2f);
        SimpleState(id + 0x60000u, 4.5f, "正面扇形（75% 提前转阶段）");
    }

    private void Phase3(uint id)
    {
        ThunderCone(id, 0f);
        QuasarOnrush(id + 0x10000u, 3.2f);
        PairsCintamani(id + 0x20000u, 10.1f);
        ArmsOfWisdom(id + 0x30000u, 3.1f);
        SimpleState(id + 0x40000u, 8.6f, "3 次全屏伤害（68% 提前转阶段）");
    }

    private void Phase4(uint id)
    {
        Cintamani(id, 3.9f, true);
        ExecuteArmsOfWisdomLightDew(id + 0x10000u, 3.1f);
        Cintamani(id + 0x20000u, 10.5f, true);
        ArmsOfWisdom(id + 0x30000u, 3.1f);
        QuasarLightDew(id + 0x40000u, 3.2f);

        ThunderDonut(id + 0x100000u, 9.3f);
        ArmsOfWisdom(id + 0x110000u, 4.2f);
        QuasarOnrushLightDew(id + 0x120000u, 3.3f);
        Cintamani(id + 0x130000u, 7.2f, true);
        ArmsOfWisdom(id + 0x140000u, 3.1f);
        ThunderCone(id + 0x150000u, 4.2f);
        PairsGnosis(id + 0x160000u, 5.1f);
        ArmsOfWisdom(id + 0x170000u, 8.3f);
        PairsQuasar(id + 0x180000u, 11.2f);
        Cintamani(id + 0x190000u, 5.7f, true);
        ArmsOfWisdom(id + 0x1A0000u, 3.1f);
        ExecuteProximityArmsOfWisdomPairs(id + 0x1B0000u, 4.2f);
        Cintamani(id + 0x1C0000u, 12.2f, true);
        ArmsOfWisdom(id + 0x1D0000u, 3.1f);
        QuasarLightDew(id + 0x1E0000u, 3.2f);

        ThunderDonut(id + 0x200000u, 9.3f);
        ArmsOfWisdom(id + 0x210000u, 4.2f);
        QuasarOnrushLightDew(id + 0x220000u, 3.3f);
        Cintamani(id + 0x230000u, 7.2f, true);
        ArmsOfWisdom(id + 0x240000u, 3.1f);
        ThunderCone(id + 0x250000u, 4.2f);
        PairsEnrage(id + 0x260000u, 8.1f);
    }

    private void PairsEnrage(uint id, float delay)
    {
        ComponentCondition<Pairs>(id, delay, static comp => comp.Active)
            .ActivateOnEnter<Pairs>();
        ComponentCondition<Pairs>(id + 1u, 5f, static comp => !comp.Active, "按颜色配对")
            .DeactivateOnExit<Pairs>();
        SimpleState(id + 0x100u, 0.3f, "狂暴");
    }

    private void ArmsOfWisdom(uint id, float delay)
    {
        Cast(id, AID.ArmsOfWisdom, delay, 4f, "死刑")
            .ActivateOnEnter<ArmsOfWisdom>()
            .DeactivateOnExit<ArmsOfWisdom>()
            .SetHint(StateMachine.StateHint.Tankbuster);
    }

    private void Gnosis(uint id, float delay)
    {
        ActorCast(id, () => Module.Enemies((uint)OID.Barbelo) is [var barbelo, ..] ? barbelo : null, AID.Gnosis, delay, 3f, false, "击退")
            .ActivateOnEnter<Gnosis>()
            .DeactivateOnExit<Gnosis>();
    }

    private void Cintamani(uint id, float delay, bool triple)
    {
        ComponentCondition<Cintamani>(id, delay, static comp => comp.NumCasts > 0, "全屏伤害（1）")
            .ActivateOnEnter<Cintamani>()
            .SetHint(StateMachine.StateHint.Raidwide);
        ComponentCondition<Cintamani>(id + 0x10u, triple ? 4.1f : 2.1f, comp => comp.NumCasts >= (triple ? 3 : 2), triple ? "全屏伤害（3）" : "全屏伤害（2）")
            .DeactivateOnExit<Cintamani>()
            .SetHint(StateMachine.StateHint.Raidwide);
    }

    private void ThunderCone(uint id, float delay)
    {
        Cast(id, AID.ThunderCone, delay, 3f, "正面扇形")
            .ActivateOnEnter<ThunderCone>()
            .DeactivateOnExit<ThunderCone>();
    }

    private void ThunderDonut(uint id, float delay)
    {
        Cast(id, AID.ThunderDonut, delay, 3f, "环形攻击")
            .ActivateOnEnter<ThunderDonut>()
            .DeactivateOnExit<ThunderDonut>();
    }

    private void Aero(uint id, float delay)
    {
        Cast(id, AID.Aero, delay, 3f, "圆形攻击")
            .ActivateOnEnter<Aero>()
            .DeactivateOnExit<Aero>();
    }

    private void RandomThunder(uint id, float delay)
    {
        CastMulti(id, [AID.ThunderDonut, AID.ThunderCone], delay, 3f, "环形／扇形")
            .ActivateOnEnter<ThunderDonut>()
            .ActivateOnEnter<ThunderCone>()
            .DeactivateOnExit<ThunderDonut>()
            .DeactivateOnExit<ThunderCone>();
    }

    private void ThunderDonutAero(uint id, float delay)
    {
        CastMulti(id, [AID.ThunderDonut, AID.Aero], delay, 3f, "环形／圆形")
            .ActivateOnEnter<ThunderDonut>()
            .ActivateOnEnter<Aero>()
            .DeactivateOnExit<ThunderDonut>()
            .DeactivateOnExit<Aero>();
    }

    private void Execute(uint id, float delay)
    {
        RandomThunder(id, delay);
        Aero(id + 0x100u, 3.2f);
        Cast(id + 0x200u, AID.Execute, 5.2f, 5f, "分身复刻")
            .ActivateOnEnter<ExecuteDonut>()
            .ActivateOnEnter<ExecuteAero>()
            .ActivateOnEnter<ExecuteCone>()
            .DeactivateOnExit<ExecuteDonut>()
            .DeactivateOnExit<ExecuteAero>()
            .DeactivateOnExit<ExecuteCone>();
    }

    private void ExecuteArmsOfWisdomLightDew(uint id, float delay)
    {
        ThunderDonut(id, delay);
        Aero(id + 0x100u, 3.1f);
        ArmsOfWisdom(id + 0x200u, 5.2f);

        CastStart(id + 0x300u, AID.Execute, 7.3f);
        ActorCastStart(id + 0x301u, () => Module.Enemies((uint)OID.Barbelo) is [var barbelo, ..] ? barbelo : null, AID.LightDewShort, 2.1f)
            .ActivateOnEnter<ExecuteDonut>()
            .ActivateOnEnter<ExecuteAero>()
            .ActivateOnEnter<ExecuteCone>();
        ActorCastEnd(id + 0x302u, () => Module.Enemies((uint)OID.Barbelo) is [var barbelo, ..] ? barbelo : null, 2f, false, "直线攻击")
            .ActivateOnEnter<LightDewShort>()
            .DeactivateOnExit<LightDewShort>();
        CastEnd(id + 0x303u, 0.9f, "分身复刻")
            .DeactivateOnExit<ExecuteDonut>()
            .DeactivateOnExit<ExecuteAero>()
            .DeactivateOnExit<ExecuteCone>();
    }

    private void CloudyHeavensScalesOfWisdom(uint id, float delay)
    {
        Targetable(id, true, delay);
        Cast(id + 0x10u, AID.CloudyHeavens, 2.1f, 3f, "全屏伤害")
            .SetHint(StateMachine.StateHint.Raidwide);
        ComponentCondition<Demiurges>(id + 0x1000u, 1.5f, static comp => comp.AddsActive, "小怪出现")
            .ActivateOnEnter<Demiurges>();
        ComponentCondition<Demiurges>(id + 0x2000u, 80f, static comp => !comp.AddsActive, "小怪狂暴", 100f)
            .ActivateOnEnter<DivineSpark>()
            .ActivateOnEnter<GnosticRant>()
            .ActivateOnEnter<GnosticSpear>()
            .ActivateOnEnter<RingOfPain>()
            .DeactivateOnExit<Demiurges>()
            .DeactivateOnExit<DivineSpark>()
            .DeactivateOnExit<GnosticRant>()
            .DeactivateOnExit<GnosticSpear>()
            .SetHint(StateMachine.StateHint.DowntimeStart);

        ComponentCondition<ScalesOfWisdom>(id + 0x3000u, 2.4f, static comp => comp.Distance > 0, "", 5)
            .ActivateOnEnter<ScalesOfWisdom>();
        ComponentCondition<ScalesOfWisdom>(id + 0x3001u, 8.0f, static comp => comp.NumCasts > 0, "天平倾斜 1");
        ComponentCondition<ScalesOfWisdom>(id + 0x3002u, 5.0f, static comp => comp.NumCasts > 1, "天平倾斜 2");
        ComponentCondition<ScalesOfWisdom>(id + 0x3003u, 4.5f, static comp => comp.RaidwideDone, "全屏伤害")
            .DeactivateOnExit<ScalesOfWisdom>()
            .SetHint(StateMachine.StateHint.Raidwide);

        Targetable(id + 0x4000u, true, 5.5f, "Boss 重新出现")
            .DeactivateOnExit<RingOfPain>();
    }

    private void Proximity(uint id, float delay)
    {
        Cast(id, AID.Quasar1, delay, 2.7f);
        ComponentCondition<QuasarProximity>(id + 0x10u, 1f, static comp => comp.Casters.Count > 0, "诱导距离衰减攻击")
            .ActivateOnEnter<QuasarProximity>();
        ComponentCondition<QuasarProximity>(id + 0x11u, 5f, static comp => comp.Casters.Count == 0, "距离衰减攻击结算")
            .DeactivateOnExit<QuasarProximity>();
    }

    private void Quasar(uint id, float delay)
    {
        Cast(id, AID.Quasar1, delay, 2.7f);
        ComponentCondition<Quasar>(id + 0x10u, 1f, static comp => comp.WeightLeft + comp.WeightRight > 0)
            .ActivateOnEnter<Quasar>();
        ComponentCondition<Quasar>(id + 0x20u, 7.8f, static comp => comp.NumCasts > 0, "天平倾斜")
            .DeactivateOnExit<Quasar>();
    }

    private void QuasarOnrush(uint id, float delay)
    {
        Cast(id, AID.Quasar2, delay, 3f);
        Targetable(id + 0x10u, false, 0.9f, "Boss 消失");
        ComponentCondition<Quasar>(id + 0x20u, 0.1f, static comp => comp.WeightLeft + comp.WeightRight > 0)
            .ActivateOnEnter<Quasar>();
        Cast(id + 0x30u, AID.Onrush, 3.2f, 3, "半场攻击")
            .ActivateOnEnter<Onrush>()
            .DeactivateOnExit<Onrush>();
        ComponentCondition<Quasar>(id + 0x40u, 1.6f, static comp => comp.NumCasts > 0, "天平倾斜")
            .DeactivateOnExit<Quasar>();
        Targetable(id + 0x50u, true, 3.6f, "Boss 重新出现");
    }

    private void QuasarLightDew(uint id, float delay)
    {
        Cast(id, AID.Quasar1, delay, 2.7f);
        ComponentCondition<Quasar>(id + 0x10u, 1f, static comp => comp.WeightLeft + comp.WeightRight > 0)
            .ActivateOnEnter<Quasar>();
        ComponentCondition<Quasar>(id + 0x20u, 7.8f, static comp => comp.NumCasts > 0, "天平倾斜")
            .DeactivateOnExit<Quasar>();
        ActorCast(id + 0x30u, () => Module.Enemies((uint)OID.Barbelo) is [var barbelo, ..] ? barbelo : null, AID.LightDewShort, 0.5f, 2f, false, "直线攻击")
            .ActivateOnEnter<LightDewShort>()
            .DeactivateOnExit<LightDewShort>();
    }

    private void QuasarOnrushLightDew(uint id, float delay)
    {
        Cast(id, AID.Quasar2, delay, 3f);
        Targetable(id + 0x10u, false, 0.9f, "Boss 消失");
        ComponentCondition<Quasar>(id + 0x20u, 0f, static comp => comp.WeightLeft + comp.WeightRight > 0)
            .ActivateOnEnter<Quasar>();
        ActorCastStart(id + 0x30u, () => Module.Enemies((uint)OID.Barbelo) is [var barbelo, ..] ? barbelo : null, AID.LightDewLong, 3.3f);
        CastStart(id + 0x31u, AID.Onrush, 3.0f)
            .ActivateOnEnter<LightDewLong>();
        ComponentCondition<Quasar>(id + 0x40u, 1.5f, static comp => comp.NumCasts > 0, "天平倾斜")
            .ActivateOnEnter<Onrush>()
            .DeactivateOnExit<Quasar>();
        CastEnd(id + 0x42u, 1.5f, "半场攻击")
            .DeactivateOnExit<Onrush>();
        ActorCastEnd(id + 0x43u, () => Module.Enemies((uint)OID.Barbelo) is [var barbelo, ..] ? barbelo : null, 1f, false, "直线攻击")
            .DeactivateOnExit<LightDewLong>();
        Targetable(id + 0x50u, true, 4.2f, "Boss 重新出现");
    }

    private void PairsCintamani(uint id, float delay)
    {
        ComponentCondition<Pairs>(id, delay, static comp => comp.Active)
            .ActivateOnEnter<Pairs>();
        ComponentCondition<Pairs>(id + 1u, 5f, static comp => !comp.Active, "按颜色配对")
            .DeactivateOnExit<Pairs>();
        Cintamani(id + 0x100u, 0.2f, false);
    }

    private void PairsGnosis(uint id, float delay)
    {
        ComponentCondition<Pairs>(id, delay, static comp => comp.Active)
            .ActivateOnEnter<Pairs>();
        ComponentCondition<Pairs>(id + 1u, 5f, static comp => !comp.Active, "按颜色配对")
            .DeactivateOnExit<Pairs>();
        Gnosis(id + 0x100u, 1.3f);
    }

    private void PairsQuasar(uint id, float delay)
    {
        ComponentCondition<Pairs>(id, delay, static comp => comp.Active)
            .ActivateOnEnter<Pairs>();
        Cast(id + 0x10u, AID.Quasar1, 1.1f, 2.7f);
        ComponentCondition<Quasar>(id + 0x20u, 1f, static comp => comp.WeightLeft + comp.WeightRight > 0)
            .ActivateOnEnter<Quasar>();
        ComponentCondition<Pairs>(id + 0x21u, 0.2f, static comp => !comp.Active, "按颜色配对")
            .DeactivateOnExit<Pairs>();
        ComponentCondition<Quasar>(id + 0x30u, 7.6f, static comp => comp.NumCasts > 0, "天平倾斜")
            .DeactivateOnExit<Quasar>();
    }

    private void ExecuteProximityArmsOfWisdomPairs(uint id, float delay)
    {
        ThunderCone(id, delay);
        Aero(id + 0x1000u, 3.1f);
        Proximity(id + 0x2000u, 3.2f);
        ArmsOfWisdom(id + 0x3000u, 2.5f);

        ComponentCondition<Pairs>(id + 0x4000u, 7.1f, static comp => comp.Active)
            .ActivateOnEnter<Pairs>();
        CastStart(id + 0x4001u, AID.Execute, 2.1f);
        ComponentCondition<Pairs>(id + 0x4002u, 2.9f, static comp => !comp.Active, "按颜色配对")
            .ActivateOnEnter<ExecuteDonut>()
            .ActivateOnEnter<ExecuteAero>()
            .ActivateOnEnter<ExecuteCone>()
            .DeactivateOnExit<Pairs>();
        CastEnd(id + 0x4003u, 2.1f, "分身复刻")
            .DeactivateOnExit<ExecuteDonut>()
            .DeactivateOnExit<ExecuteAero>()
            .DeactivateOnExit<ExecuteCone>();
    }
}
