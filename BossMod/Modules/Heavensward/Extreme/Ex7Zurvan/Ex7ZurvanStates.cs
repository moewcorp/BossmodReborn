namespace BossMod.Heavensward.Extreme.Ex7Zurvan;

sealed class Ex7ZurvanStates : StateMachineBuilder
{
    readonly Ex7Zurvan _module;

    public Ex7ZurvanStates(Ex7Zurvan module) : base(module)
    {
        _module = module;
        SimplePhase(0, Phase1, "P1 和 P2（至 89%）")
            .ActivateOnEnter<P2Eidos>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<P2Eidos>()?.PhaseIndex ?? 0) >= 1;
        SimplePhase(1, Phase2, "P2（至 74%）")
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<P2Eidos>()?.PhaseIndex ?? 0) >= 2;
        SimplePhase(2, Phase3, "P2（至小怪全部击杀）")
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<P2Eidos>()?.PhaseIndex ?? 0) >= 3;
        DeathPhase(3, Phase4);
    }

    private void Phase1(uint id)
    {
        Phase1Platforms(id, 9.2f);
        Phase2EarlyWaveCannon(id + 0x10000u, 9f);
    }

    private void Phase2(uint id)
    {
        Phase2EarlySoar(id, 6.2f);
        Phase2EarlySoar(id + 0x100000u, 6.2f);
    }

    private void Phase3(uint id)
    {
        MetalCutter(id, 7.3f);
        MetalCutter(id + 0x10000u, 4.1f);
        MetalCutter(id + 0x20000u, 4.1f);
        Phase2Icy(id + 0x30000u, 3.3f);
        Phase2Adds(id + 0x40000u, 6.8f);
    }

    private void Phase4(uint id)
    {
        ActorTargetable(id, _module.BossP2, true, 27.9f, "重新出现");
        Phase2BrokenSeals(id + 0x100000u, 6.2f, 5);
        Phase2BrokenSeals(id + 0x200000u, 6.2f, 7);
    }

    private void Phase1Platforms(uint id, float delay)
    {
        ComponentCondition<P1Platforms>(id, delay, static comp => comp.ForbiddenPlatforms.Count >= 1)
            .ActivateOnEnter<P1MetalCutter>()
            .ActivateOnEnter<P1Platforms>();
        ActorCastStart(id + 0x10u, _module.BossP1, AID.FlareStar, 3.2f, true);
        ComponentCondition<P1Platforms>(id + 0x20u, 1.8f, static comp => comp.NumCasts >= 1, "东侧平台")
            .ActivateOnEnter<P1FlareStar>();
        ActorCastEnd(id + 0x30u, _module.BossP1, 1.2f, true);
        ComponentCondition<P1FlareStar>(id + 0x40u, 0.6f, static comp => comp.NumCasts > 0, "地面圈")
            .DeactivateOnExit<P1FlareStar>();

        ComponentCondition<P1Platforms>(id + 0x100u, 4.5f, static comp => comp.ForbiddenPlatforms.Count >= 2);
        ComponentCondition<P1Platforms>(id + 0x110u, 5.0f, static comp => comp.NumCasts >= 2, "北侧平台");

        ComponentCondition<P1Platforms>(id + 0x200u, 5.2f, static comp => comp.ForbiddenPlatforms.Count >= 3)
            .DeactivateOnExit<P1MetalCutter>();
        ActorCast(id + 0x210u, _module.BossP1, AID.FlareStar, 0.1f, 3, true)
            .ActivateOnEnter<P1FlareStar>();
        ComponentCondition<P1FlareStar>(id + 0x220u, 0.6f, static comp => comp.NumCasts > 0, "地面圈")
            .DeactivateOnExit<P1FlareStar>();
        ComponentCondition<P1Platforms>(id + 0x230u, 1.3f, static comp => comp.NumCasts >= 3, "西侧平台");

        ComponentCondition<P1Purge>(id + 0x300u, 3.6f, static comp => comp.NumCasts > 0, "全屏伤害")
            .ActivateOnEnter<P1Purge>()
            .DeactivateOnExit<P1Purge>()
            .SetHint(StateMachine.StateHint.Raidwide);
        ActorTargetable(id + 0x310u, _module.BossP1, false, 9f, "消失")
            .DeactivateOnExit<P1Platforms>()
            .SetHint(StateMachine.StateHint.DowntimeStart);
    }

    private void Phase2EarlyWaveCannon(uint id, float delay)
    {
        ActorTargetable(id, _module.BossP2, true, delay, "重新出现")
            .SetHint(StateMachine.StateHint.DowntimeEnd);
        SimpleState(id + 0x100u, 3.2f, "待定（至 89%）")
            .ActivateOnEnter<P2MetalCutter>();
    }

    private void Phase2EarlySoar(uint id, float delay)
    {
        MetalCutter(id, delay);
        MetalCutter(id + 0x10000u, 5.1f);
        Soar(id + 0x20000u, 5.1f);
        MetalCutter(id + 0x30000u, 3.1f);
        MetalCutter(id + 0x40000u, 5.1f);
        DemonsClaw(id + 0x50000u, 5.2f);
    }

    private void Phase2Icy(uint id, float delay)
    {
        ActorCastStart(id, _module.BossP2, AID.BitingHalberd, delay, true)
            .ActivateOnEnter<P2IcyVoidzone>();
        ActorCastEnd(id + 1u, _module.BossP2, 5f, true, "正面扇形")
            .ActivateOnEnter<P2BitingHalberd>()
            .DeactivateOnExit<P2BitingHalberd>();
        SouthernCross(id + 0x100u, 3.2f);
        ActorCastStartMulti(id + 0x200u, _module.BossP2, [AID.BitingHalberd, AID.TailEnd, AID.Ciclicle], 6.8f, true)
            .ActivateOnEnter<P2SouthernCrossVoidzone>()
            .ActivateOnEnter<P2MetalCutter>()
            .DeactivateOnExit<P2MetalCutter>();
        ActorCastEnd(id + 0x201u, _module.BossP2, 5f, true, "扇形／靠近／远离")
            .ActivateOnEnter<P2BitingHalberd>()
            .ActivateOnEnter<P2TailEnd>()
            .ActivateOnEnter<P2Ciclicle>()
            .DeactivateOnExit<P2SouthernCrossVoidzone>()
            .DeactivateOnExit<P2BitingHalberd>()
            .DeactivateOnExit<P2TailEnd>()
            .DeactivateOnExit<P2Ciclicle>();
        ActorTargetable(id + 0x300u, _module.BossP2, false, 3.2f, "消失")
            .DeactivateOnExit<P2IcyVoidzone>();
    }

    private void Phase2Adds(uint id, float delay)
    {
        ComponentCondition<P2ExecratedWill>(id, delay, static comp => comp.ActiveActorsCount != 0, "第 1 波小怪")
            .ActivateOnEnter<P2ExecratedWill>();
        SimpleState(id + 0x100, 100u, "第 1 波：坦克和范围怪在北。第 2 波：坦克在西、法系在东、凝视怪在南。第 3 波：坦克在南、范围怪与法系在东、凝视怪在北")
            .ActivateOnEnter<P2ExecratedWit>()
            .ActivateOnEnter<P2ExecratedWile>()
            .ActivateOnEnter<P2ExecratedThew>()
            .ActivateOnEnter<P2Comet>()
            .ActivateOnEnter<P2MeracydianFear>();
    }

    private void Phase2BrokenSeals(uint id, float delay, int firstTyrfings)
    {
        BrokenSeal(id, delay, firstTyrfings);
        MetalCutter(id + 0x10000u, 6.2f);
        BrokenSeal(id + 0x20000u, 5.1f, firstTyrfings + 1);
        MetalCutter(id + 0x30000u, 6.2f);
        Soar(id + 0x40000u, 5.1f);
        DemonsClaw(id + 0x50000u, 3.1f);
    }

    private State MetalCutter(uint id, float delay)
    {
        return ComponentCondition<P2MetalCutter>(id, delay, static comp => comp.NumCasts > 0, "顺劈")
            .ActivateOnEnter<P2MetalCutter>()
            .DeactivateOnExit<P2MetalCutter>()
            .SetHint(StateMachine.StateHint.Tankbuster);
    }

    private void Soar(uint id, float delay)
    {
        ActorCastStart(id, _module.BossP2, AID.Soar, delay, true);
        ActorCastEnd(id + 1u, _module.BossP2, 5, true, "飞翔")
            .ActivateOnEnter<P2SoarTwinSpirit>();
        ActorTargetable(id + 0x10u, _module.BossP2, false, 0.2f);
        ComponentCondition<P2SoarTwinSpirit>(id + 0x20u, 9.0f, static comp => comp.NumCasts > 0, "冲锋")
            .ActivateOnEnter<P2SoarFlamingHalberd>()
            .ActivateOnEnter<P2SoarDemonicDiveCoolFlame>()
            .DeactivateOnExit<P2SoarTwinSpirit>();
        ComponentCondition<P2SoarFlamingHalberd>(id + 0x21u, 0.1f, static comp => !comp.Active)
            .DeactivateOnExit<P2SoarFlamingHalberd>();
        ComponentCondition<P2SoarDemonicDiveCoolFlame>(id + 0x30u, 5.1f, static comp => comp.Stacks.Count == 0, "分摊")
            .ActivateOnEnter<P2SoarFlamingHalberdVoidzone>();
        ComponentCondition<P2SoarDemonicDiveCoolFlame>(id + 0x31u, 0.9f, static comp => !comp.Active, "分散")
            .DeactivateOnExit<P2SoarDemonicDiveCoolFlame>();
        ActorTargetable(id + 0x40u, _module.BossP2, true, 2.2f, "重新出现")
            .DeactivateOnExit<P2SoarFlamingHalberdVoidzone>();
    }

    private void DemonsClaw(uint id, float delay)
    {
        ActorCastStart(id, _module.BossP2, AID.DemonsClaw, delay, true);
        ActorCastEnd(id + 1u, _module.BossP2, 3f, true, "击退死刑")
            .ActivateOnEnter<P2DemonsClawKnockback>()
            .ActivateOnEnter<P2DemonsClawWaveCannon>()
            .DeactivateOnExit<P2DemonsClawKnockback>();
        ComponentCondition<P2DemonsClawWaveCannon>(id + 0x10u, 2.1f, static comp => comp.Source != null || comp.Target == null || comp.Target.IsDead)
            .SetHint(StateMachine.StateHint.BossCastStart);
        ActorCastEnd(id + 0x11u, _module.BossP2, 5, true, "范围分摊")
            .DeactivateOnExit<P2DemonsClawWaveCannon>();
    }

    private void SouthernCross(uint id, float delay)
    {
        ActorCast(id, _module.BossP2, AID.SouthernCross, delay, 3f, true, "诱导地面圈");
        ComponentCondition<P2SouthernCross>(id + 0x10u, 3.6f, static comp => comp.NumCasts > 0, "地面圈结算")
            .ActivateOnEnter<P2SouthernCross>()
            .DeactivateOnExit<P2SouthernCross>();
    }

    private void BrokenSeal(uint id, float delay, int tyrfings)
    {
        ActorCastStart(id + 0x100u, _module.BossP2, AID.WaveCannonSolo, delay + 3f, true)
            .ActivateOnEnter<P2BrokenSeal>()
            .ActivateOnEnter<P2WaveCannon>();
        ActorCastEnd(id + 0x101u, _module.BossP2, 5f, true, "波动炮")
            .DeactivateOnExit<P2WaveCannon>();

        ActorCast(id + 0x200u, _module.BossP2, AID.Tyrfing, 4.4f, 3, true, $"多段死刑（{tyrfings}）")
            .SetHint(StateMachine.StateHint.Tankbuster);
        ComponentCondition<P2TyrfingFire>(id + 0x210u, tyrfings * 1.0f + 0.3f, static comp => comp.NumCasts > 0, "范围死刑", 10f)
            .ActivateOnEnter<P2TyrfingFire>()
            .DeactivateOnExit<P2TyrfingFire>()
            .SetHint(StateMachine.StateHint.Tankbuster);

        SouthernCross(id + 0x300u, 3.2f);
        MetalCutter(id + 0x400u, 1.6f)
            .ActivateOnEnter<P2SouthernCrossVoidzone>();
        ActorCast(id + 0x500u, _module.BossP2, AID.BrokenSeal, 6.2f, 3u, true)
            .DeactivateOnExit<P2SouthernCrossVoidzone>();
        ActorCastStartMulti(id + 0x510u, _module.BossP2, [AID.BitingHalberd, AID.TailEnd, AID.Ciclicle], 10.5f, true);
        ComponentCondition<P2BrokenSeal>(id + 0x520u, 1.2f, static comp => comp.NumCasts > 0, "踩塔", 2)
            .ActivateOnEnter<P2BitingHalberd>()
            .ActivateOnEnter<P2TailEnd>()
            .ActivateOnEnter<P2Ciclicle>()
            .DeactivateOnExit<P2BrokenSeal>();
        ActorCastEnd(id + 0x530u, _module.BossP2, 3.8f, true, "扇形／靠近／远离")
            .DeactivateOnExit<P2BitingHalberd>()
            .DeactivateOnExit<P2TailEnd>()
            .DeactivateOnExit<P2Ciclicle>();
    }
}
