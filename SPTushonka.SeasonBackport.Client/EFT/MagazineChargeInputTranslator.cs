using System;
using EFT.InputSystem;
using Il2CppInterop.Runtime.Injection;

namespace EFT;

internal sealed class MagazineChargeInputTranslator : DummyHandsInputTranslator
{
    private readonly IMagazineChargeHandsController _controller;

    public MagazineChargeInputTranslator(IntPtr pointer)
        : base(pointer) { }

    public MagazineChargeInputTranslator(IMagazineChargeHandsController controller)
        : base(ClassInjector.DerivedConstructorPointer<MagazineChargeInputTranslator>())
    {
        ClassInjector.DerivedConstructorBody(this);
        _controller = controller;
    }

    public override InputNode.ETranslateResult TranslateCommand(ECommand command)
    {
        switch (command)
        {
            case ECommand.ToggleShooting:
            case ECommand.ToggleAlternativeShooting:
            case ECommand.PressAlternativeShooting:
                _controller.Remove();
                break;
            case ECommand.CheckAmmo:
                _controller.CheckAmmo();
                break;
        }

        return InputNode.ETranslateResult.Ignore;
    }
}
