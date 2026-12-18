using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using RandomPatches.RandomPatchesCode.Powers;

namespace RandomPatches.RandomPatchesCode.Powers;

public class DrawFewerCardsPower() : RandomPatchesPower
{
    public override PowerType Type =>
        PowerType.Debuff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        return player == Owner.Player ? count - Amount : count;
    }

    public override async Task AfterModifyingHandDraw()
    {
        await PowerCmd.Remove(this);
    }
}