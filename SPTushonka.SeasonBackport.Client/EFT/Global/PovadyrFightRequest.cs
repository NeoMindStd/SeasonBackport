using System;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.Povodyr.Brain;
using SPTushonka.SeasonBackport.Povodyr.Suite;

public class PovadyrFightRequest : FightRequestLayer
{
    private const int LayerPriority = 90;

    private readonly SuiteBot _member;

    public PovadyrFightRequest(IntPtr pointer)
        : base(pointer) { }

    internal PovadyrFightRequest(SuiteBot member)
        : base(ClassInjector.DerivedConstructorPointer<PovadyrFightRequest>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<FightRequestLayer>(this, member.Bot, LayerPriority);
        _member = member;
    }

    private bool HasGrenadeRequest
    {
        get { return _owner.BotRequestController.CurRequest?.TryCast<ThrowGrenadeRequest>() != null; }
    }

    public override string Name()
    {
        return "povadyrFR";
    }

    public override bool ShallUseNow()
    {
        return _member.IsWithBoss && (HasGrenadeRequest || base.ShallUseNow());
    }

    public override AICoreActionEnd EndThrowGrenadeFromPlace()
    {
        return HasGrenadeRequest ? LayerResult.Continue : FinishNodeLogic;
    }

    public override AICoreActionEnd EndRunAndThrowGrenadeFromPlace()
    {
        return HasGrenadeRequest ? LayerResult.Continue : FinishNodeLogic;
    }
}
