namespace BossMod.Stormblood.Extreme.Ex3Shinryu;

class Ex3ShinryuStates : StateMachineBuilder
{
    private float _t = -10.2f;

    public Ex3ShinryuStates(BossModule module) : base(module)
    {
        SimplePhase(0, Phase1, "P1：方格地板")
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || Module.PrimaryActor.CastInfo?.IsSpell(AID.DarkMatter) == true;
        DeathPhase(1, id => AllComponents(SimpleState(id, 10000f, "P2 + P3")));
    }

    private void Phase1(uint id)
    {
        AllComponents(BossCast(id, AID.EarthenFuryVisual, 0f, 10f, "大地之怒（全屏伤害，地板开裂）")).SetHint(StateMachine.StateHint.Raidwide);
        At(id + 0x10, 21.0f, "四组锁链");
        BossCast(id + 0x20, AID.TidalWaveVisual, 23.2f, 10f, "巨浪（击退）").SetHint(StateMachine.StateHint.Knockback);
        At(id + 0x30, 38.2f, "尾巴点名");
        WingCast(id + 0x40, OID.LeftWing, AID.SummonIcicle, 46.3f, 4f, "冰柱");
        At(id + 0x50, 56.1f, "尾击 + 冰柱");
        WingCastMulti(id + 0x60, OID.RightWing, [AID.LevinboltVisual, AID.HypernovaVisual], 60.4f, 8f, "闪电（分散）或超新星（分摊）");
        WingCast(id + 0x70, OID.LeftWing, AID.IceStormVisual, 77.4f, 6f, "冰风暴（全屏伤害）").SetHint(StateMachine.StateHint.Raidwide);
        At(id + 0x80, 83.5f, "龙拳（中央）");
        BossCast(id + 0x90, AID.AkhMorn, 92.6f, 4f, "死亡轮回（双坦分摊三次）").SetHint(StateMachine.StateHint.Tankbuster);
        BossCastMulti(id + 0xA0, [AID.HellfireVisual, AID.JudgmentBoltVisual], 101.9f, 10f, "地狱之火（进水）或制裁之雷（出水），另有冰柱").SetHint(StateMachine.StateHint.Raidwide);
        At(id + 0xB0, 127.0f, "尾巴点名");
        WingCast(id + 0xC0, OID.RightWing, AID.LevinboltVisual, 130.1f, 8f, "闪电（分散）");
        At(id + 0xD0, 145.0f, "尾击");
        WingCast(id + 0xE0, OID.LeftWing, AID.IceStormVisual, 147.2f, 6f, "冰风暴（全屏伤害）").SetHint(StateMachine.StateHint.Raidwide);
        At(id + 0xF0, 154.1f, "两组锁链（坦克和治疗）");
        BossCast(id + 0x100, AID.EarthBreath, 163.3f, 6f, "大地吐息（两人引导）");
        BossCast(id + 0x110, AID.AkhMorn, 172.7f, 4f, "死亡轮回（双坦分摊三次）").SetHint(StateMachine.StateHint.Tankbuster);
        WingCast(id + 0x120, OID.LeftWing, AID.IceStormVisual, 176.7f, 6f, "冰风暴（全屏伤害）").SetHint(StateMachine.StateHint.Raidwide);
        BossCast(id + 0x130, AID.DiamondDustVisual, 187.0f, 10f, "钻石星尘（全屏伤害、薄冰、治疗连线）").SetHint(StateMachine.StateHint.Raidwide);
        At(id + 0x140, 214.3f, "龙灵出现（治疗它们）");
        At(id + 0x150, 222.2f, "尾巴点名，龙翼滑翔开始");
        At(id + 0x160, 240.1f, "尾击");
        At(id + 0x170, 251.5f, "龙翼滑翔结束");
        WingCast(id + 0x180, OID.LeftWing, AID.SummonIcicle, 253.4f, 4f, "冰柱");
        BossCast(id + 0x190, AID.AkhMorn, 257.4f, 4f, "死亡轮回（双坦分摊三次）").SetHint(StateMachine.StateHint.Tankbuster);
        BossCast(id + 0x1A0, AID.AerialBlastVisual, 270.7f, 10f, "大气爆发（击退）+ 超级旋风").SetHint(StateMachine.StateHint.Knockback);
        BossCast(id + 0x1B0, AID.EarthBreath, 301.6f, 6f, "大地吐息（两人引导）");
        At(id + 0x1C0, 324.6f, "旋转冲锋");
        WingCast(id + 0x1D0, OID.RightWing, AID.HypernovaVisual, 331.6f, 8f, "超新星（分摊）");
        SimpleState(id + 0x1E0, 60f, "死亡轮回、闪电、巨浪、暗物质");
    }

    private State BossCast(uint id, AID aid, float at, float castTime, string name)
    {
        var s = Cast(id, aid, at - _t, castTime, name);
        _t = at + castTime;
        return s;
    }

    private State BossCastMulti(uint id, AID[] aids, float at, float castTime, string name)
    {
        var s = CastMulti(id, aids, at - _t, castTime, name);
        _t = at + castTime;
        return s;
    }

    private Actor? FirstOf(OID oid)
    {
        var actors = Module.Enemies((uint)oid);
        return actors.Count != 0 ? actors[0] : null;
    }

    private State WingCast(uint id, OID wing, AID aid, float at, float castTime, string name)
    {
        var s = ActorCast(id, () => FirstOf(wing), aid, at - _t, castTime, false, name);
        _t = at + castTime;
        return s;
    }

    private State WingCastMulti(uint id, OID wing, AID[] aids, float at, float castTime, string name)
    {
        var s = ActorCastMulti(id, () => FirstOf(wing), aids, at - _t, castTime, false, name);
        _t = at + castTime;
        return s;
    }

    private State At(uint id, float at, string name)
    {
        var s = Timeout(id, at - _t, name);
        _t = at;
        return s;
    }

    private static State AllComponents(State s) => s
        .ActivateOnEnter<ArenaChanges>()
        .ActivateOnEnter<EarthenFury>()
        .ActivateOnEnter<EarthenFurySmash>()
        .ActivateOnEnter<Hellfire>()
        .ActivateOnEnter<JudgmentBolt>()
        .ActivateOnEnter<DiamondDust>()
        .ActivateOnEnter<IceStorm>()
        .ActivateOnEnter<DarkMatter>()
        .ActivateOnEnter<Protostar>()
        .ActivateOnEnter<TailSpit>()
        .ActivateOnEnter<Enrage>()
        .ActivateOnEnter<TidalWave>()
        .ActivateOnEnter<AerialBlast>()
        .ActivateOnEnter<SuperCyclone>()
        .ActivateOnEnter<Levinbolt>()
        .ActivateOnEnter<LevinboltAOE>()
        .ActivateOnEnter<Hypernova>()
        .ActivateOnEnter<IcicleAdds>()
        .ActivateOnEnter<IcicleImpact>()
        .ActivateOnEnter<Spikesicle>()
        .ActivateOnEnter<SpikesicleKnockback>()
        .ActivateOnEnter<AkhMorn>()
        .ActivateOnEnter<EarthBreath>()
        .ActivateOnEnter<Dragonfist>()
        .ActivateOnEnter<GyreCharge>()
        .ActivateOnEnter<BurningChains>()
        .ActivateOnEnter<TailMarker>()
        .ActivateOnEnter<TailSlap>()
        .ActivateOnEnter<ThinIce>()
        .ActivateOnEnter<Dragonflight>()
        .ActivateOnEnter<Cocoons>()
        .ActivateOnEnter<DragonAdds>()
        .ActivateOnEnter<MeteorImpact>()
        .ActivateOnEnter<MeteorImpact2>()
        .ActivateOnEnter<Touchdown>()
        .ActivateOnEnter<Fireball>()
        .ActivateOnEnter<BlazingTrail>()
        .ActivateOnEnter<SpikedTail>()
        .ActivateOnEnter<DeathSentence>()
        .ActivateOnEnter<CocoonSpread>()
        .ActivateOnEnter<TeraSlash>()
        .ActivateOnEnter<AtomicRay>()
        .ActivateOnEnter<AetherialRay>()
        .ActivateOnEnter<Wormwail>()
        .ActivateOnEnter<BenightingBreath>();
}
