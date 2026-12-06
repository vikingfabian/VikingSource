using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Players.Profile;
using VikingEngine.LootFest.Players;

namespace VikingEngine.DSSWars.Communication
{
   
    class DiplomacyActionManager
    {
        LocalPlayer player;
        Faction botFaction;
        DiplomaticRelation selectedRelation;
        bool againstDark;


        public List<DiplomacyOption> diplomacyOptionsToBot(LocalPlayer player, Faction botFaction)
        {
            List<DiplomacyOption> result = new List<DiplomacyOption>();

            if (player == null || botFaction == null)
            {
                return result;
            }

            this.player = player;
            this.botFaction = botFaction;

            selectedRelation = DssRef.world.diplomacy.GetRelation(player.pfaction, botFaction.pfaction);//player.faction.diplomaticRelations[botFaction.myIndex];
            //if (selectedRelation == null)
            //{
            //    return result;
            //}
            againstDark = botFaction.WantToAllyAgainstDark() && player.pfaction.GetFaction().player.profile.flag.moralSide == MoralSide.Light;

            if (selectedRelation.SpeakTerms > SpeakTerms.SpeakTermsN2_None)
            {
                if (selectedRelation.Relation <= RelationType.RelationTypeN4_War)
                {
                    bool available = canForgePeace(false, out int cost);
                    DiplomacyOption truce = new DiplomacyOption()
                    {
                        toRelation = RelationType.RelationTypeN2_Truce,
                        available = available,
                        cost = cost,
                    };
                    result.Add(truce);
                }
                else if (selectedRelation.Relation == RelationType.RelationTypeN2_Truce)
                {
                    bool available = canExtendTruce(out int cost);
                    DiplomacyOption extendTruce = new DiplomacyOption()
                    {
                        toRelation = RelationType.ExtendTruce,
                        available = available,
                        cost = cost,
                    };
                    result.Add(extendTruce);
                }

                if (selectedRelation.Relation <= RelationType.RelationTypeN2_Truce)
                {
                    bool available = canForgePeace(true, out int cost);
                    DiplomacyOption peace = new DiplomacyOption()
                    {
                        toRelation = RelationType.RelationType1_Peace,
                        available = available,
                        cost = cost,
                    };
                    result.Add(peace);
                }

                if (selectedRelation.Relation == RelationType.RelationType0_Neutral ||
                        selectedRelation.Relation == RelationType.RelationType1_Peace)
                {
                    bool available = canForgeAlliance(false, out int cost);
                    DiplomacyOption friendly = new DiplomacyOption()
                    {
                        toRelation = RelationType.RelationType2_Good,
                        available = available,
                        cost = cost,
                    };
                    result.Add(friendly);
                }

                if (!player.pfaction.GetFaction().quickMatchFaction)
                {
                    if (selectedRelation.Relation == RelationType.RelationType2_Good)
                    {
                        bool available = canForgeAlliance(true, out int cost);
                        DiplomacyOption ally = new DiplomacyOption()
                        {
                            toRelation = RelationType.RelationType3_Ally,
                            available = available,
                            cost = cost,
                        };
                        result.Add(ally);
                    }

                    if (selectedRelation.Relation == RelationType.RelationType3_Ally)
                    {
                        bool available = canMakeServant(out int cost);
                        DiplomacyOption servant = new DiplomacyOption()
                        {
                            toRelation = RelationType.RelationType4_Servant,
                            available = available,
                            cost = cost,
                        };
                        result.Add(servant);
                    }
                }
            }

            if (selectedRelation.Relation >= RelationType.RelationType2_Good)
            {
                DiplomacyOption endRelation = new DiplomacyOption()
                {
                    toRelation = RelationType.RelationType0_Neutral,
                    available = true,
                    cost = Diplomacy.EndRelationCost(selectedRelation.Relation)
                };
                result.Add(endRelation);
            }
            if (selectedRelation.Relation > RelationType.RelationTypeN3_Mobilization)
            {
                DiplomacyOption declareWar = new DiplomacyOption()
                {
                    toRelation = RelationType.RelationTypeN4_War,
                    available = true,
                    cost = Diplomacy.DeclareWarCost(selectedRelation.Relation)
                };
                result.Add(declareWar);
            }

            return result;
        }

        bool canForgePeace(bool peace_notTruce, out int cost)
        {
            cost = Diplomacy.EndWarCost(botFaction, selectedRelation.Relation, selectedRelation.SpeakTerms, againstDark, peace_notTruce);
            return player.diplomaticPoints.Int() >= cost;
        }
        bool canExtendTruce(out int cost)
        {
            cost = Diplomacy.ExtendTruceCost();
            return player.diplomaticPoints.Int() >= cost;
        }
        bool canForgeAlliance(bool ally_notFriend, out int cost)
        {
            cost = Diplomacy.AllianceCost(player, botFaction, selectedRelation.Relation, selectedRelation.SpeakTerms, againstDark, ally_notFriend, out _);
            return player.diplomaticPoints.Int() >= cost;
        }
        bool canMakeServant(out int cost)
        {
            cost = Diplomacy.MakeServantCost(player, againstDark);

            return selectedRelation.Relation == RelationType.RelationType3_Ally &&
                player.pfaction.GetFaction().militaryStrength >= Diplomacy.MiltitaryStrengthXServant * botFaction.militaryStrength &&
                player.diplomaticPoints.Int() >= cost &&
                botFaction.cities.Count <= DssRef.world.diplomacy.ServantMaxCities &&
                hasStrongerFoe();
        }
        bool hasStrongerFoe()
        {
            List<PFaction> wars = new List<PFaction>(8);
            DssRef.world.diplomacy.collectWars(botFaction.pfaction, wars);

            foreach (var w in wars)
            {
                if (w.GetFaction().militaryStrength > botFaction.militaryStrength * 1.2f)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
