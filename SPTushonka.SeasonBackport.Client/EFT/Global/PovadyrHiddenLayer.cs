using System;
using EFT;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.Povodyr.Brain;

public class PovadyrHiddenLayer : BaseLogicLayer
{
    private const int LayerPriority = 200;

    public PovadyrHiddenLayer(IntPtr pointer)
        : base(pointer) { }

    public PovadyrHiddenLayer(BotOwner bot)
        : base(ClassInjector.DerivedConstructorPointer<PovadyrHiddenLayer>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<BaseLogicLayer>(this, bot, LayerPriority);
    }

    public override string Name()
    {
        return "PovadyrHidden";
    }

    public override bool ShallUseNow()
    {
        return true;
    }

    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        return LayerResult.Do(BotLogicDecision.holdPosition, "hidden");
    }

    public override AICoreActionEnd ShallEndCurrentDecision(AICoreActionResult<BotLogicDecision, CoreActionResultParams> curDecision)
    {
        return curDecision.Action == BotLogicDecision.holdPosition ? LayerResult.Continue : FinishNodeLogic;
    }
}
