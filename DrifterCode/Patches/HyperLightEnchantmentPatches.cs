using System.Reflection;
using BaseLib.Abstracts;
using Drifter.DrifterCode.Character;
using Drifter.DrifterCode.Enchantments;
using Drifter.DrifterCode.Hooks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Drifter.DrifterCode.Patches;

public static class HyperLightEnchantmentPatches
{
    private static bool IsHyperLight(CardModel card) => card?.Enchantment is HyperLight;
    [ThreadStatic] public static bool _readingModifiedEnergy;

    [HarmonyPatch(typeof(CardEnergyCost), nameof(CardEnergyCost.GetWithModifiers))]
    public static class EnergyCostPatch
    {
        static void Postfix(CardModel ____card, ref int __result)
        {
            if (!IsHyperLight(____card) || _readingModifiedEnergy) return;
            if (CustomResources<ChargeResource>.Cost(____card) is not null)
            {
                CustomResources<ChargeResource>.Cost(____card).SetCustomBaseCost(__result * 3);
                if (____card.CombatState is null)
                    CustomResources<ChargeResource>.SetCanonicalCost(____card, __result * 3);
            }
            __result = 0;
        }
    }
}