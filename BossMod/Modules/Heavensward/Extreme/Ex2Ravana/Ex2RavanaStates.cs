namespace BossMod.Heavensward.Extreme.Ex2Ravana;

sealed class Ex2RavanaStates : StateMachineBuilder
{
    private int _numBlades;
    private int _numAtma;
    private int _numTapasya;

    public Ex2RavanaStates(BossModule module) : base(module)
    {
        SimplePhase(default, Phase1, "P1：武毅化身")
            .ActivateOnEnter<Avatars>()
            .ActivateOnEnter<IronGates>()
            .ActivateOnEnter<BlindingBlade>()
            .ActivateOnEnter<TheSeeing>()
            .ActivateOnEnter<AtmaLinga>()
            .ActivateOnEnter<Tapasya>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Avatars>()?.NumScorpion ?? 0) >= 1;
        SimplePhase(1u, Phase2, "P2：光焰【序】和【破】")
            .ActivateOnEnter<PreludeToLiberation>()
            .ActivateOnEnter<PreludeToLiberationLine>()
            .ActivateOnEnter<LiberationPuddles>()
            .ActivateOnEnter<LiberationSpread>()
            .ActivateOnEnter<Liberation>()
            .ActivateOnEnter<LiberationKnockback>()
            .ActivateOnEnter<LiberationClones>()
            .ActivateOnEnter<LiberationCharges>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Avatars>()?.NumDragonfly ?? 0) >= 1;
        SimplePhase(2u, Phase3, "P3：幻蝶")
            .ActivateOnEnter<BlindingBlade>()
            .ActivateOnEnter<TheSeeing>()
            .ActivateOnEnter<AtmaLinga>()
            .ActivateOnEnter<Tapasya>()
            .ActivateOnEnter<WarlordFlame>()
            .ActivateOnEnter<BloodyFuller>()
            .ActivateOnEnter<Chandrahas>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Avatars>()?.NumBeetle ?? 0) >= 1;
        SimplePhase(3u, Phase4, "P4：甲壳化身")
            .ActivateOnEnter<PillarsOfHeaven>()
            .ActivateOnEnter<PillarsOfHeavenKnockback>()
            .ActivateOnEnter<LaughingRose>()
            .ActivateOnEnter<Surpanakha>()
            .ActivateOnEnter<TheRoseOfConquest>()
            .ActivateOnEnter<TheRoseOfConquestOrbs>()
            .ActivateOnEnter<TheRoseOfHate>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Avatars>()?.NumScorpion ?? 0) >= 2;
        SimplePhase(4u, Phase5, "P5：光焰【急】和【灭】")
            .ActivateOnEnter<SwiftLiberation>()
            .ActivateOnEnter<SwiftLiberationRect>()
            .ActivateOnEnter<SwiftLiberationCharges>()
            .ActivateOnEnter<LiberationSpread>()
            .ActivateOnEnter<FinalLiberation>()
            .ActivateOnEnter<FinalLiberationCharges>()
            .ActivateOnEnter<LiberationDonut>()
            .ActivateOnEnter<LiberationCircle>()
            .ActivateOnEnter<LiberationCircleKnockback>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Avatars>()?.NumDragonfly ?? 0) >= 2;
        SimplePhase(5u, Phase6, "P6：武毅化身")
            .ActivateOnEnter<BlindingBlade>()
            .ActivateOnEnter<TheSeeing>()
            .ActivateOnEnter<AtmaLinga>()
            .ActivateOnEnter<Tapasya>()
            .ActivateOnEnter<WarlordFlame>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Avatars>()?.NumBeetle ?? 0) >= 2;
        SimplePhase(6u, Phase4, "P7：甲壳化身")
            .ActivateOnEnter<PillarsOfHeaven>()
            .ActivateOnEnter<PillarsOfHeavenKnockback>()
            .ActivateOnEnter<LaughingRose>()
            .ActivateOnEnter<Surpanakha>()
            .ActivateOnEnter<TheRoseOfConquest>()
            .ActivateOnEnter<TheRoseOfConquestOrbs>()
            .ActivateOnEnter<TheRoseOfHate>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || Module.FindComponent<Avatars>() is Avatars a && (a.NumScorpion >= 3 || a.NumDragonfly >= 3);
        DeathPhase(7u, PhaseLoop)
            .ActivateOnEnter<Chandrahas>()
            .ActivateOnEnter<BlindingBlade>()
            .ActivateOnEnter<TheSeeing>()
            .ActivateOnEnter<AtmaLinga>()
            .ActivateOnEnter<Tapasya>()
            .ActivateOnEnter<WarlordFlame>()
            .ActivateOnEnter<BloodyFuller>()
            .ActivateOnEnter<PreludeToLiberation>()
            .ActivateOnEnter<PreludeToLiberationLine>()
            .ActivateOnEnter<LiberationPuddles>()
            .ActivateOnEnter<LiberationSpread>()
            .ActivateOnEnter<Liberation>()
            .ActivateOnEnter<LiberationKnockback>()
            .ActivateOnEnter<LiberationClones>()
            .ActivateOnEnter<LiberationCharges>()
            .ActivateOnEnter<SwiftLiberation>()
            .ActivateOnEnter<SwiftLiberationRect>()
            .ActivateOnEnter<SwiftLiberationCharges>()
            .ActivateOnEnter<FinalLiberation>()
            .ActivateOnEnter<FinalLiberationCharges>()
            .ActivateOnEnter<LiberationDonut>()
            .ActivateOnEnter<LiberationCircle>()
            .ActivateOnEnter<LiberationCircleKnockback>()
            .ActivateOnEnter<PillarsOfHeaven>()
            .ActivateOnEnter<PillarsOfHeavenKnockback>()
            .ActivateOnEnter<LaughingRose>()
            .ActivateOnEnter<Surpanakha>()
            .ActivateOnEnter<TheRoseOfConquest>()
            .ActivateOnEnter<TheRoseOfConquestOrbs>()
            .ActivateOnEnter<TheRoseOfHate>();
    }

    private void Phase1(uint id)
    {
        for (var i = 0u; i < 5u; ++i)
        {
            var cid = id + i * 0x100000u;
            BladeSeeingAtma(cid, i == 0u ? 6.2f : 9.2f, 4.2f);
            Tapasya(cid + 0x10000u, 6.2f);
            AtmaLinga(cid + 0x20000u, 7.2f);
            BladeSeeingAtma(cid + 0x30000u, 3.1f, 5.2f);
        }
        SimpleState(id + 0x800000u, 100f, "光焰化身");
    }

    private void Phase2(uint id)
    {
        Cast(id, AID.PreludeToLiberation, 9.4f, 16f, "离开中央");
        ComponentCondition<PreludeToLiberationLine>(id + 0x10u, 4.2f, static comp => comp.Casters.Count != 0);
        ComponentCondition<PreludeToLiberationLine>(id + 0x11u, 3.9f, static comp => comp.NumCasts != 0, "直线攻击");
        ComponentCondition<LiberationSpread>(id + 0x20u, 6.2f, static comp => comp.NumFinishedSpreads != 0, "分散");
        Cast(id + 0x30u, AID.Liberation, 9.8f, 16f, "Boss 背后");
        ComponentCondition<LiberationClones>(id + 0x40u, 4.2f, static comp => comp.NumCasts >= 1, "分身 1");
        ComponentCondition<LiberationClones>(id + 0x41u, 3f, static comp => comp.NumCasts >= 4, "分身 4");
        ComponentCondition<LiberationCharges>(id + 0x50u, 4f, static comp => comp.NumCasts >= 1, "冲锋 1");
        ComponentCondition<LiberationCharges>(id + 0x51u, 4.5f, static comp => comp.NumCasts >= 4, "冲锋 4");
        SimpleState(id + 0x60u, 100f, "武毅化身");
    }

    private void Phase3(uint id)
    {
        Cast(id, AID.WarlordShell, 5.1f, 2f, "外壳");
        Seeing(id + 0x10u, 3.6f);
        Seeing(id + 0x20u, 6.4f);
        ComponentCondition<BloodyFuller>(id + 0x100u, 80.9f, static comp => comp.Casters.Count != 0, "神通力");
        ComponentCondition<BloodyFuller>(id + 0x101u, 5f, static comp => comp.NumCasts != 0, "全屏伤害")
            .SetHint(StateMachine.StateHint.Raidwide);
        ComponentCondition<Chandrahas>(id + 0x110u, 10.7f, static comp => comp.NumCasts != 0, "明月之笑", 15f)
            .SetHint(StateMachine.StateHint.Raidwide);
        SimpleState(id + 0x120u, 100f, "甲壳化身");
    }

    private void Phase4(uint id)
    {
        Cast(id, AID.PillarsOfHeaven, 5f, 3f, "击退")
            .SetHint(StateMachine.StateHint.Raidwide);
        ComponentCondition<LaughingRose>(id + 0x10u, 7.1f, static comp => comp.NumFinishedStacks != 0, "分摊");
        ComponentCondition<Surpanakha>(id + 0x20u, 16.2f, static comp => comp.NumCasts >= 1, "穿甲散弹 1")
            .SetHint(StateMachine.StateHint.Tankbuster);
        ComponentCondition<Surpanakha>(id + 0x21u, 6.5f, static comp => comp.NumCasts >= 4, "穿甲散弹 4")
            .SetHint(StateMachine.StateHint.Tankbuster);
        Cast(id + 0x30u, AID.TheRoseOfHate, 5.5f, 3f, "直线攻击");
        ComponentCondition<Surpanakha>(id + 0x40u, 5.7f, static comp => comp.NumCasts >= 5, "穿甲散弹 5")
            .SetHint(StateMachine.StateHint.Tankbuster);
        ComponentCondition<Surpanakha>(id + 0x41u, 15.8f, static comp => comp.NumCasts >= 12, "穿甲散弹 12")
            .SetHint(StateMachine.StateHint.Tankbuster);
        Cast(id + 0x50u, AID.PillarsOfHeaven, 2.1f, 3f, "击退")
            .SetHint(StateMachine.StateHint.Raidwide);
        ComponentCondition<LaughingRose>(id + 0x60u, 7.1f, static comp => comp.NumFinishedStacks >= 2, "分摊");
        SimpleState(id + 0x70u, 100f, "光焰化身");
    }

    private void Phase5(uint id)
    {
        Cast(id, AID.SwiftLiberation, 9.4f, 17f, "光焰【急】");
        ComponentCondition<SwiftLiberationCharges>(id + 0x10u, 0.2f, static comp => comp.NumCasts >= 1, "冲锋 1");
        ComponentCondition<SwiftLiberationCharges>(id + 0x11u, 9f, static comp => comp.NumCasts >= 4, "冲锋 4");
        ComponentCondition<SwiftLiberationRect>(id + 0x20u, 4.2f, static comp => comp.NumCasts != 0, "直线攻击");
        ComponentCondition<LiberationSpread>(id + 0x30u, 3.2f, static comp => comp.NumResolvedSets >= 1, "分散");
        Cast(id + 0x40u, AID.FinalLiberation, 9.6f, 17f, "光焰【灭】");
        ComponentCondition<FinalLiberationCharges>(id + 0x50u, 0.1f, static comp => comp.NumCasts >= 1, "冲锋 1");
        ComponentCondition<LiberationSpread>(id + 0x60u, 8f, static comp => comp.NumResolvedSets >= 2, "分散");
        ComponentCondition<FinalLiberationCharges>(id + 0x70u, 0.1f, static comp => comp.NumCasts >= 3, "冲锋 2");
        Cast(id + 0x80u, AID.LiberationDonut, 3f, 3f, "靠近");
        Cast(id + 0x90u, AID.LiberationCircle, 3.1f, 3f, "远离");
        SimpleState(id + 0xA0u, 100f, "武毅化身");
    }

    private void Phase6(uint id)
    {
        _numAtma = 0;
        Cast(id, AID.WarlordShell, 5f, 2f, "外壳");
        Seeing(id + 0x10u, 3.6f);
        AtmaLinga(id + 0x20u, 4.2f);
        Seeing(id + 0x30u, 2.3f);
        SimpleState(id + 0x40u, 100f, "甲壳化身");
    }

    private void PhaseLoop(uint id)
    {
        ComponentCondition<BloodyFuller>(id, 60f, static comp => comp.Casters.Count != 0, "狂暴", 10000f)
            .SetHint(StateMachine.StateHint.Raidwide);
        SimpleState(id + 0x10u, 10000f, "明月之笑循环");
    }

    private void BladeSeeingAtma(uint id, float delay, float atmaDelay)
    {
        BlindingBlade(id, delay);
        Seeing(id + 0x100u, 3.3f);
        AtmaLinga(id + 0x200u, atmaDelay);
    }

    private void BlindingBlade(uint id, float delay)
    {
        var n = ++_numBlades;
        ComponentCondition<BlindingBlade>(id, delay, comp => comp.NumCasts >= n, "顺劈")
            .SetHint(StateMachine.StateHint.Tankbuster);
    }

    private void Seeing(uint id, float delay)
    {
        CastMulti(id, [AID.TheSeeingLeft, AID.TheSeeingRight, AID.TheSeeingWings], delay, 1.5f, "格挡");
    }

    private void AtmaLinga(uint id, float delay)
    {
        var n = ++_numAtma;
        ComponentCondition<AtmaLinga>(id, delay, comp => comp.NumCasts >= n, "全屏伤害")
            .SetHint(StateMachine.StateHint.Raidwide);
    }

    private void Tapasya(uint id, float delay)
    {
        var n = ++_numTapasya;
        ComponentCondition<Tapasya>(id, delay, comp => comp.NumTapasya >= n, "鬼武神");
    }
}
