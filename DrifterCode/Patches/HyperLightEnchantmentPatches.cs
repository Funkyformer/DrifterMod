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
            if (IsHyperLight(____card) && !_readingModifiedEnergy)
                __result = 0;
        }
    }

    // Trigger AfterCostModified for all local modifier methods
    [HarmonyPatch(typeof(CardEnergyCost))]
    public static class CallAfterCostModifiedPatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            List<MethodBase> methods = new List<MethodBase>();
            methods.Add(typeof(CardEnergyCost).Method(nameof(CardEnergyCost.SetUntilPlayed)));
            methods.Add(typeof(CardEnergyCost).Method(nameof(CardEnergyCost.SetThisTurnOrUntilPlayed)));
            methods.Add(typeof(CardEnergyCost).Method(nameof(CardEnergyCost.SetThisTurn)));
            methods.Add(typeof(CardEnergyCost).Method(nameof(CardEnergyCost.SetThisCombat)));
            methods.Add(typeof(CardEnergyCost).Method(nameof(CardEnergyCost.AddUntilPlayed)));
            methods.Add(typeof(CardEnergyCost).Method(nameof(CardEnergyCost.AddThisTurnOrUntilPlayed)));
            methods.Add(typeof(CardEnergyCost).Method(nameof(CardEnergyCost.AddThisTurn)));
            methods.Add(typeof(CardEnergyCost).Method(nameof(CardEnergyCost.AddThisCombat)));
            return methods;
        }
        
        static void Postfix(CardEnergyCost __instance)
        {
            DrifterHooks.AfterCostModified(__instance._card.CombatState, __instance._card);
        }
    }
    
    // Correct the charge cost of enchanted cards
    [HarmonyPatch(typeof(CustomResourceCost<ChargeResource>), "GetWithModifiers")]
    public static class GetWithModifiersPatch
    {
        static void Postfix(CustomResourceCost<ChargeResource> __instance, ref int __result)
        {
            var Card = __instance._card;
            int energyCost = Card.EnergyCost.Canonical;
            if (IsHyperLight(Card) && energyCost > 0)
            {
                _readingModifiedEnergy = true;
                energyCost = 3 * Card.EnergyCost.GetWithModifiers(CostModifiers.All);
                _readingModifiedEnergy = false;
                __result = energyCost;
            }
        }
    }
    
    // Trigger AfterCostModified for global modifiers
    [HarmonyPatch]
    public class ModifyEnergyCostInCombatPatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            var modifyMethod = typeof(AbstractModel).GetMethod("TryModifyEnergyCostInCombat");
            yield return modifyMethod;

            foreach (var type in AccessTools.AllTypes()
                         .Where(t => t.IsSubclassOf(typeof(AbstractModel)) && !t.IsAbstract))
            {
                var method = type.GetMethod("TryModifyEnergyCostInCombat",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                if (method != null && method.DeclaringType != typeof(AbstractModel))
                    yield return method;
            }
        }

        static void Prefix(CardModel card)
        {
            DrifterHooks.AfterCostModified(card.CombatState, card);
        }
    }

}

    // [HarmonyPatch(typeof(CustomResourceCost<ChargeResource>), nameof(CustomResourceCost<ChargeResource>.Canonical), MethodType.Getter)]
    // public static class ChargeCanonicalPatch
    // {
    //     static void Postfix(CustomResourceCost<ChargeResource> __instance, ref int __result)
    //     {
    //         var Card = __instance._card;
    //         var energyCost = Card.EnergyCost.Canonical;
    //         if (IsHyperLight(Card) && energyCost > 0)
    //         {
    //             _readingModifiedEnergy = true;
    //             energyCost = 3 * Card.EnergyCost.GetWithModifiers(CostModifiers.All);
    //             _readingModifiedEnergy = false;
    //             __result = energyCost;
    //         }
    //     }
    // }
    // [HarmonyPatch(typeof(CustomResources<ChargeResource>), nameof(CustomResources<ChargeResource>.CanonicalCost))]
    // public static class ChargePatch
    // {
    //     static void Postfix(CardModel card, ref int __result)
    //     {
    //         var energyCost = card.EnergyCost.Canonical;
    //         if (IsHyperLight(card) && energyCost > 0)
    //         {
    //             _readingModifiedEnergy = true;
    //             energyCost = 3 * card.EnergyCost.GetWithModifiers(CostModifiers.All);
    //             _readingModifiedEnergy = false;
    //             __result = energyCost;
    //         }
    //     }
//     }
// }