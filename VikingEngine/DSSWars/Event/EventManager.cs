using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Data.GameClient;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.Core.DSSWars.Map.MapData;
using VikingEngine.DebugExtensions;
using VikingEngine.DSSWars.Battle;
using VikingEngine.DSSWars.Communication;
using VikingEngine.DSSWars.Conscript;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Interface.CutScene;
using VikingEngine.DSSWars.Interface.HudPinUi;
using VikingEngine.DSSWars.Players;


namespace VikingEngine.DSSWars.Event
{
    partial class EventManager
    {
        public List<City> factories = new List<City>(3);

        Time dyingFactionsTimer = Time.Zero;

        ConcurrentQueue<AbsStoryEvent> mainStory = new ConcurrentQueue<AbsStoryEvent>();

        public int maxWarsJuggles = 0;
        bool gameHasEnded = false;

        public EventManager()
        {
            lib.DoNothing();
        }

        virtual public void onGameStarted()
        { }

        public void onTutorialEnd()
        {
            if (PlatformSettings.STEAM_DEMO &&
                !DssRef.state.LocalHost().profile.casualControls)
            {
                onDemoTimeUp();
            }
        }

        protected void onDemoTimeUp()
        {
            DssRef.state.LocalHost().hud.messages.Add(DssRef.lang.Demo_TimesUp_Title, DssRef.lang.Demo_EndInOneMinuteDescription, SoundLib.forYourInformation);
            new Timer.TimedAction3ArgTrigger_InGame<GameEndReason, VictoryType, MatchResult>(triggerGameEnd, GameEndReason.TimesUp, VictoryType.None, null, TimeExt.MinuteInSeconds * 1f);
        }

        public AbsStoryEvent CurrentEvent()
        {
            mainStory.TryPeek(out var ev);
            return ev;
        }

        public int StoryIndex()
        {
            mainStory.TryPeek(out var ev);
            if (ev == null)
            {
                return EventsOrder.StoryEnd;
            }
            return ev.OrderIndex();
        }

        virtual public void asyncUpdate(float time)
        {
            if (DssRef.state.host)
            {
                mainStory.TryPeek(out var ev);//var ev = mainStory.FirstOrDefault();
                if (ev != null)
                {
                    if (ev.asyncUpdate(time))
                    {
                        mainStory.TryDequeue(out _);
                        if (mainStory.TryPeek(out var next))
                        {
                            next.onStart();
                        }
                    }
                }

                asyncUpdateDyingFactions(time);

                asyncUpdateTooPeaceful(time);

            }

            if (Ref.peRnd.ChanceF(0.1f))
            {
                asyncCheckVictory();
            }

        }



        void asyncCheckVictory()
        {
            if (DssRef.difficulty.setting_gameMode == GameModeMainType.Spectator)
            {
                return;
            }

            int dominationCount = DssRef.storage.ruleset_instance.mapSize.GetSizeCategory() > MapSizeCategory.Small ? 5 : 3;
            
            foreach (var p in DssRef.state.localPlayers)
            {
                
                int hillFriends = 0;
                //int allyCount = 0;
                p.alliedFactions_build.Clear();
                int warCount = 0;
                bool worldPeace = true;

                float warStrength = 0;
                float peaceStrength = p.pfaction.GetFaction().PotensialMilitaryStrength();

                RelationsLoop loop = new RelationsLoop(p.pfaction);

                while (loop.Next())
                {
                    if (loop.OtherFaction(out var otherFaction) && otherFaction.isAlive)
                    {
                        var relation = loop.Relation();

                        //if (relation.Relation == RelationType.RelationTypeN2_Truce)
                        //{
                        //    lib.DoNothing();
                        //}


                        if (relation.Relation >= RelationType.RelationType3_Ally)
                        {
                            p.alliedFactions_build.Add(loop.OtherFaction_P());
                            //allyCount++;
                            if (otherFaction.factiontype == FactionType.BramblebrookHill ||
                                otherFaction.factiontype == FactionType.Tumblehill)
                            {
                                hillFriends++;
                            }
                        }
                        else if (relation.Relation <= RelationType.RelationTypeN2_Truce)
                        {
                            warCount++;
                            warStrength += otherFaction.PotensialMilitaryStrength();

                            if (HudPinManager.DisplayRelation(relation.Relation))
                            {
                                lock (p.hud.pins.relationPins)
                                {
                                    p.hud.pins.relationPins.Add(loop.OtherFaction_P());
                                }
                            }
                        }

                        if (relation.Relation < RelationType.RelationType1_Peace && relation.SpeakTerms != SpeakTerms.SpeakTermsN2_None)
                        {
                            worldPeace = false;
                        }
                        else
                        {
                            peaceStrength += otherFaction.PotensialMilitaryStrength();
                        }
                    }

                }

                p.warCount = warCount;
                lock (p.alliedFactions)
                {
                    var store = p.alliedFactions;
                    p.alliedFactions = p.alliedFactions_build;
                    p.alliedFactions_build = store;
                }
                if (p.alliedFactions.Count != p.alliedFactions_build.Count)
                { 
                    DssRef.achieve.onAllyCount(p.alliedFactions.Count);
                }
                if (hillFriends >= 2)
                {
                    DssRef.achieve.UnlockAchievement_async(AchievementIndex.worthy_friends);
                }

                if (worldPeace && peaceStrength > warStrength && p.pfaction.GetFaction().cities.Count < DssRef.world.claimedCityCount / 2)
                {
                    Ref.update.AddSyncAction(new SyncAction1Arg<VictoryType>(victory, VictoryType.WorldPeace));
                    return;
                }


                bool domination = true;

                int missingCities = 0;
                var citiesC = DssRef.world.cities.counter();
                //foreach (var city in DssRef.world.cities)
                while (citiesC.Next())
                {
                    if (!citiesC.sel.IsInitialized || (/*city.cityType > CityType.UnClaimed &&*/ citiesC.sel.pfaction != p.pfaction))
                    {
                        missingCities++;
                        if (missingCities > dominationCount)
                        { 
                            domination = false;
                            break;
                        }
                    }
                }
                if (domination)
                {
                    Ref.update.AddSyncAction(new SyncAction1Arg<VictoryType>(victory, VictoryType.Domination));
                    return;
                }

            }            
            
        }

        public bool RunAi()
        {
            mainStory.TryPeek(out var storyevent);
            if (storyevent != null)
            {
                return storyevent.RunAi();
            }

            return true;
        }

        public bool MayAttackPlayer()
        {
            mainStory.TryPeek(out var storyevent);
            if (storyevent != null)
            {
                return storyevent.MayAttackPlayer();
            }

            return true;
        }

        //public bool RunWarmanager()
        //{
        //    return nextEvent > EventType.WarmanagerDelay;
        //}

        public void onGameStart(bool newGame)
        {
            if (newGame)
            {
                if (DssRef.difficulty.setting_gameMode == GameModeMainType.QuickMatch)
                {
                    addStoryEvent(new List<AbsStoryEvent>
                        {
                            new StoryEvent_Tutorial(),
                            new StoryEvent_AiDelay(),
                            new StoryEvent_QuickMatch(),
                        }, true);
                }
                else
                {


                    if (DssRef.difficulty.setting_gameMode != GameModeMainType.Spectator)
                    {

                        if (DssRef.difficulty.runStory &&
                            PlatformSettings.STEAM_DEMO == false)
                        {
                            if (DssRef.difficulty.setting_gameMode == GameModeMainType.FullStory)
                            {
                                addStoryEvent(new List<AbsStoryEvent>
                                {
                                    new StoryEvent_Tutorial(),
                                    new StoryEvent_AiDelay(),
                                    new StoryEvent_AiWarDelay(),
                                    new StoryEvent_FirstAttack(),
                                    new StoryEvent_WarmanagerDelay(),
                                    new StoryEvent_Barbarians(),
                                    new StoryEvent_Mercenaries(),
                                    new StoryEvent_Cohalition(),
                                    new StoryEvent_DarkLordWarning(),
                                    new StoryEvent_DarkLord(),
                                    new StoryEvent_DefeatTheBoss(),
                                }, true);
                            }
                            else if (DssRef.difficulty.setting_gameMode == GameModeMainType.QuickBoss)
                            {
                                addStoryEvent(new List<AbsStoryEvent>
                                {
                                    new StoryEvent_Tutorial(),
                                    new StoryEvent_AiDelay(),
                                    new StoryEvent_AiWarDelay(),
                                    new StoryEvent_WarmanagerDelay(),
                                    new StoryEvent_DarkLordWarning(),
                                    new StoryEvent_DarkLord(),
                                    new StoryEvent_DefeatTheBoss(),
                                }, true);
                            }
                            else
                            {
                                throw new NotImplementedException();
                            }
                        }
                        else
                        {
                            addStoryEvent(new List<AbsStoryEvent>
                            {
                                new StoryEvent_Tutorial(),
                                new StoryEvent_AiDelay(),
                                new StoryEvent_AiWarDelay(),
                                new StoryEvent_WarmanagerDelay(),
                            }, true);
                        }
                    }

                    if (DssRef.difficulty.runStory/* == GameModeMainType.FullStory*/)
                    {
                        //Prepare secret alliances
                        var DarkFollower = DssRef.settings.Faction_DarkFollower;
                        var SouthHara = DssRef.settings.Faction_SouthHara;
                        var UnitedKingdom = DssRef.settings.Faction_UnitedKingdom;


                        DssRef.world.diplomacy.SetRelationType(DarkFollower, SouthHara, PFaction.Empty, RelationType.RelationType2_Good, null, null, true);
                        DssRef.world.diplomacy.SetRelationType(DarkFollower, UnitedKingdom, PFaction.Empty, RelationType.RelationType3_Ally, null, null, true);
                        DssRef.world.diplomacy.SetRelationType(UnitedKingdom, SouthHara, PFaction.Empty, RelationType.RelationType2_Good, null, null, true);
                    }

                    DssRef.world.diplomacy.SetRelationType(PFaction.Empty, PFaction.Empty, PFaction.Empty, RelationType.RelationType2_Good, null, null, true); //test

                    //Setup dying war
                    dyingFactionsTimer = new Time(5, TimeUnit.Minutes);

                    DssRef.world.diplomacy.SetRelationType(DssRef.settings.Faction_DyingMonger, DssRef.settings.Faction_DyingHate, PFaction.Empty, RelationType.RelationTypeN5_TotalWar);
                    DssRef.world.diplomacy.SetRelationType(DssRef.settings.Faction_DyingMonger, DssRef.settings.Faction_DyingDestru, PFaction.Empty, RelationType.RelationTypeN5_TotalWar);
                    DssRef.world.diplomacy.SetRelationType(DssRef.settings.Faction_DyingHate, DssRef.settings.Faction_DyingDestru, PFaction.Empty, RelationType.RelationTypeN5_TotalWar);

                    //void secretAlliance(Faction faction1, Faction faction2)
                    //{
                    //    ref var relation =  ref DssRef.world.diplomacy.GetRefRelation_Safe(faction1.myIndex, faction2.myIndex);
                    //    relation.SetRelation(RelationType.RelationType3_Ally, out _);
                    //    relation.secret = true;
                    //}
                }
            }
        }

        public void addStoryEvent(List<AbsStoryEvent> events, bool replace)
        {
            if (replace)
            {
                mainStory.Clear();
            }

            foreach (var m in events)
            {
                mainStory.Enqueue(m);
            }
            
            if (replace)
            {

                if (mainStory.TryPeek(out var first))
                {
                    first.onStart();
                }
            }
        }

        public void writeGameState(System.IO.BinaryWriter w)
        {
            w.Write(Ref.TotalGameTimeSec);

            //w.Write((int)nextEvent);
            //w.Write((int)eventState);

            //prepareTime.writeGameState(w);
            //checkTime.writeGameState(w);
            //triggerTime.writeGameState(w);

            //triggerTimeSpan_Minutes.Write(w);
            //nextExpectedPlayerSize.Write(w);

            //IOLib.WriteObjectList(w, playerMostSouthCity);
            //IOLib.WriteBinaryList(w, spawnPos_Player);
            //IOLib.WriteObjectList(w, darkLordAvailableFactions);
            //IOLib.WriteObjectList(w, darkLordAllies);
            w.Write(gameHasEnded);

            var storyArray = mainStory.ToArray();
            w.Write((byte)mainStory.Count);

            for (int i = 0; i < storyArray.Length; ++i)
            {
                var ev = storyArray[i];
                w.Write((byte)ev.StoryEventType());
                if (ev.HasSaveData())
                {
                    w.Write(true);
                    ev.writeGameState(w);
                }
                else
                {
                    w.Write(false);
                }
            }

            dyingFactionsTimer.write(w);
            w.Write((ushort)maxWarsJuggles);
            
            
        }
        public void readGameState(System.IO.BinaryReader r, int subVersion, ObjectPointerCollection pointers)
        {
            //float eventPrepareTimeSec;
            //float eventCheckGameTimeSec;
            //float eventTriggerGameTimeSec;

            //if (subVersion >= 47)
            //{
            Ref.TotalGameTimeSec = r.ReadSingle();
            
            if (subVersion >= 90)
            {
                gameHasEnded = r.ReadBoolean();
            }
            //}
            if (subVersion < 57)
            {
                //OLD (only preserved for demo)
                var nextEvent = (EventType)r.ReadInt32();
                var eventState = (EventState)r.ReadInt32();

                new TimeInGameCountdown().readGameState(r);
                new TimeInGameCountdown().readGameState(r);
                new TimeInGameCountdown().readGameState(r);


                new IntervalF().Read(r);
                new IntervalF().Read(r);

                var playerMostSouthCity = arraylib.ToArray_Safe(IOLib.ReadObjectList<City>(r));
                var spawnPos_Player = arraylib.ToArray_Safe(IOLib.ReadBinaryList<IntVector2>(r));
                var darkLordAvailableFactions = IOLib.ReadObjectList<Faction>(r);
                var darkLordAllies = IOLib.ReadObjectList<Faction>(r);

                mainStory.Clear();
            }
            else
            {
                //NEW
                mainStory.Clear();
                int mainStoryCount = r.ReadByte();
                for (int i = 0; i < mainStoryCount; ++i)
                {
                    var type = (EventType)r.ReadByte();
                    if (subVersion < 82)
                    { //old
                        if (type == (EventType)255)
                        {
                            type = EventType.Tutorial;
                        }
                        else
                        {
                            type++;
                        }
                    }
                    var ev = CreateEvent(type);
                    if (ev != null)
                    {
                        mainStory.Enqueue(ev);
                        if (r.ReadBoolean())
                        {
                            ev.readGameState(r, subVersion, pointers);
                        }
                    }
                    else
                    {
                        r.ReadBoolean();
                    }
                }
            }

            dyingFactionsTimer.read(r);
            dyingFactionsTimer.MilliSeconds = Bound.Min(dyingFactionsTimer.MilliSeconds, 1);

            if (subVersion >= 72)
            { 
                maxWarsJuggles = r.ReadUInt16();
            }
        }

        public void loadCleanup()
        {
            //var current = CurrentEvent();
            //if (current != null)
            //{
            //    if (current.StoryEventType() > EventType.Barbarians)
            //    {
            //        var f = DssRef.world.faction(DssRef.settings.Faction_Barbarian);
            //        if (f != null)
            //        {
            //            f.GetPlayer().protectedFromDelete = false;
            //        }
            //    }

            //    if (current.StoryEventType() > EventType.Mercenaries)
            //    {
            //        var f = DssRef.world.faction(DssRef.settings.Faction_SouthHara);
            //        if (f != null)
            //        {
            //            f.GetPlayer().protectedFromDelete = false;
            //        }
            //    }

            //    if (current.StoryEventType() > EventType.Boss)
            //    {
            //        if (DssRef.settings.darkLordPlayer != null)
            //        {
            //            DssRef.settings.darkLordPlayer.protectedFromDelete = false;
            //        }
            //    }
            //}
        }

        public void onBattleEnd_async(AbsArmy army, InBattleWith inBattleWith)
        {
            if (army.pfaction.TryGetLocalPlayer(out var localPlayer) &&
                inBattleWith.ContainsFaction(FactionType.Barbarians) && 
                Bound.IsWithin(StoryIndex(), EventsOrder.Barbarians, EventsOrder.Barbarians +1))
            {
                localPlayer.barbarianKiller = true;
            }
        }

        public void onFactionDestroyed(Faction faction)
        {
            //Happens in one second update
            switch (faction.factiontype)
            { 
                case FactionType.Barbarians:
                    foreach (var p in DssRef.state.localPlayers)
                    {
                        if (p.barbarianKiller)
                        {
                            p.barbarianKiller = false;

                            IntVector2 onTile = p.pfaction.GetFaction().mainCity.ArmySpawnTilePos();
                            var mainArmy = p.pfaction.GetFaction().NewArmy(onTile);
                            {
                                SoldierConscriptProfile SoldierProfile = new SoldierConscriptProfile()
                                {
                                    conscript = new ConscriptProfile()
                                    {
                                        man = Resource.ItemResourceType.NobleMen,
                                        weapon = Resource.ItemResourceType.HandSpear,
                                        armorLevel = Resource.ItemResourceType.FullPlateArmor,
                                        animal = Resource.ItemResourceType.WarHorse,
                                        mountArmor = Resource.ItemResourceType.MountFullPlateArmor,
                                        training = TrainingLevel.Champion,
                                        specialization = SpecializationType.Traditional,
                                    }
                                };

                                for (int i = 0; i < 4; ++i)
                                {
                                    new SoldierGroup(mainArmy, SoldierProfile, mainArmy.position);
                                }
                            }
                            //mainArmy.tagBack = CityTagBack.Blue;
                            //mainArmy.tagArt = ArmyTagArt.LevelMaster;
                            mainArmy.Tag = new MapObjectTag(CityTagBack.Blue, MapObjectTag.Tag_LevelMaster);
                            mainArmy.setAsStartArmy();

                            p.hud.messages.Add(DssRef.lang.EventMessage_DarkHordeKiller_Title, DssRef.lang.EventMessage_DarkHordeKiller_Message, SoundLib.goodNews);

                            DssRef.achieve.UnlockAchievement_onAny_100(AchievementIndex.barbarian_bane_any, AchievementIndex.barbarian_bane_100);
                        }
                    }
                    break;
                
                case FactionType.DarkLord:
//#if DEBUG
//                    if (DssRef.settings.darkLordPlayer != faction.player)
//                    {
//                        throw new Exception();
//                    }
//#endif
                    victory(VictoryType.DefeatBoss);
                    break;

                case FactionType.UnitedKingdom:
                    if (IsStoryBeforeBoss() && DssRef.world.diplomacy.InWarWithPlayer(faction.pfaction))
                    {
                        DssRef.achieve.UnlockAchievement_onAny_100(AchievementIndex.early_uk_any, AchievementIndex.early_uk_100);
                    }
                    break;

                case FactionType.DarkFollower:
                    if (IsStoryBeforeBoss() && DssRef.world.diplomacy.InWarWithPlayer(faction.pfaction))
                    {
                        DssRef.achieve.UnlockAchievement_onAny_100(AchievementIndex.early_dread_any, AchievementIndex.early_dread_100);
                    }
                    break;
            }

            foreach (var p in DssRef.state.localPlayers)
            {
                if (DssRef.world.diplomacy.GetRelation(faction.pfaction, p.pfaction).InWar())
                {
                    //var citiesC = p.faction.cities.counter();
                    //while (citiesC.Next())
                    //{
                    SpottedPointerArrayCounter citiesC = new SpottedPointerArrayCounter();
                    while (citiesC.Next(ref p.pfaction.GetFaction().cities, DssRef.world.cities, out City citySel))
                    {
                        if (citySel.previousOwner == faction.myIndex && 
                            (citySel.myIndex == faction.lostCity_Time0 || citySel.myIndex == faction.lostCity_Time1))
                        { //Credited with killing off the faction
                            p.factionsTerminated++;

                            if (DssRef.difficulty.setting_gameMode == GameModeMainType.FullStory)
                            {
                                switch (p.factionsTerminated)
                                {
                                    case 0:
                                        DssRef.achieve.UnlockAchievement_on75(AchievementIndex.purge_nation_tier1);
                                        break;
                                    case 4:
                                        DssRef.achieve.UnlockAchievement_on75(AchievementIndex.purge_nation_tier2);
                                        break;
                                    case 12:
                                        DssRef.achieve.UnlockAchievement_on75(AchievementIndex.purge_nation_tier3);
                                        break;

                                }
                            }

                            if (p.firstAttacker == faction.pfaction)
                            { 
                                DssRef.achieve.UnlockAchievement_onAny_100(AchievementIndex.destroy_first_attacker_any, AchievementIndex.destroy_first_attacker_100);

                                if (DssRef.achieve.difficultyPerc >= 290)
                                {
                                    DssRef.achieve.UnlockAchievement(AchievementIndex.destroy_first_attacker_300);
                                }
                            }
                        }
                    }
                }
            }

                
            
        }

        bool IsStoryBeforeBoss()
        {
            if (DssRef.difficulty.runStory/* .setting_gameMode == GameModeMainType.FullStory*/)
            {
                var current = CurrentEvent();
                if (current != null && current.OrderIndex() < EventsOrder.DarkLord)
                {
                    return true;
                }
            }
            return false;
        }

        //void prepareNext()
        //{
        //    eventState = 0;
        //    switch (nextEvent)
        //    {
        //        case EventType.AiWarDelay:
        //            {
        //                triggerTimeSpan_Minutes = IntervalF.NoInterval(15);
        //            }
        //            break;
        //        case EventType.WarmanagerDelay:
        //            {
        //                triggerTimeSpan_Minutes = IntervalF.NoInterval(20);
        //            }
        //            break;
        //        case EventType.SouthShips:
        //            {
        //                triggerTimeSpan_Minutes = new IntervalF(3.6f, 4.5f) * TimeExt.HourInMinutes;
        //                nextExpectedPlayerSize = new IntervalF(DssConst.HeadCityStartMaxWorkForce * 2f, DssConst.HeadCityStartMaxWorkForce * 4f);
        //            }
        //            break;
        //        case EventType.DarkLordWarning:
        //            {
        //                triggerTimeSpan_Minutes = new IntervalF(22f, 28f) * TimeExt.HourInMinutes;
        //                nextExpectedPlayerSize = new IntervalF(DssConst.HeadCityStartMaxWorkForce * 4f, DssConst.HeadCityStartMaxWorkForce * 8f);
        //            }
        //            break;
        //        case EventType.DarkLord:
        //            {
        //                triggerTimeSpan_Minutes = IntervalF.NoInterval(1f * TimeExt.HourInMinutes);
        //            }
        //            break;
        //    }

        //    prepareTime.zero();
        //    checkTime.start(TimeLength.FromMinutes(triggerTimeSpan_Minutes.Min)); 
        //}

        public void TestNextEvent()
        {
            mainStory.TryPeek(out var storyevent);
            if (storyevent != null)
            {
                DssRef.state.localPlayers[0].hud.messages.Add(
                        "Test event", storyevent.StoryEventType().ToString(), null);
                storyevent.TriggerNow();
                //checkTime.start(1);
                //triggerTime.start(2);
                //triggerTimeSpan_Minutes = IntervalF.NoInterval(0.1f);
            }
        }

        


        void asyncUpdateDyingFactions(float time)
        { 
            if (dyingFactionsTimer.CountDown_IfActive(time))
            {
                //var monger = DssRef.world.faction(DssRef.settings.Faction_DyingMonger);
                //var hate = DssRef.world.faction(DssRef.settings.Faction_DyingHate);
                //var destru = DssRef.world.faction(DssRef.settings.Faction_DyingDestru);

                var factions =  new List<PFaction>() 
                {
                    DssRef.settings.Faction_DyingMonger, DssRef.settings.Faction_DyingHate, DssRef.settings.Faction_DyingDestru,
                };

                foreach (var pfaction in factions)
                {
                    if (pfaction.TryGetFaction(out var faction))//faction != null)
                    {
                        faction.growthMultiplier = 0.5f;
                        faction.addGold_factionWide(-10000);
                        //var citiesC = faction.cities.counter();
                        //while (citiesC.Next())
                        //{
                        //    citiesC.sel.gold = -2000;
                        //}
                        faction.hasDeserters = true;
                    }
                }
            }
        }

        
                   

        

        //void asyncPrepare(ref float time)
        //{
        //    switch (nextEvent)
        //    {
        //        case EventType.SouthShips:
        //            {
        //                int mostSouth = 0;
        //                foreach (var p in DssRef.state.localPlayers)
        //                {
        //                    if (p.faction.mainCity != null && p.faction.mainCity.tilePos.Y > mostSouth)
        //                    {
        //                        mostSouth = p.faction.mainCity.tilePos.Y;
        //                    }
        //                }

        //                int diff = DssRef.world.Size.Y - mostSouth;
        //                //Remove two seconds for each tile
        //                time -= diff * 2f;
        //            }
        //            break;

        //        case EventType.DarkLord:
        //            //Find a starting faction, a bit away from the player
        //            //darkLordAvailableFactions = new List<Faction>(32);

        //            Rectangle2 mapCenter = new Rectangle2(IntVector2.Zero, DssRef.world.Size);
        //            mapCenter.AddRadius(-mapCenter.Height / 8);

        //            List<Faction> perfectPosition = new List<Faction>();
        //            List<Faction> available = new List<Faction>();
        //            darkLordAllies = new List<Faction>(16);

        //            var factionC = DssRef.world.factions.counter();

        //            while (factionC.Next())
        //            {
        //                if (
        //                    (
        //                        factionC.sel.factiontype == FactionType.DefaultAi ||
        //                        factionC.sel.factiontype == FactionType.DarkFollower ||
        //                        factionC.sel.factiontype == FactionType.Barbarians ||
        //                        factionC.sel.factiontype == FactionType.SouthHara
        //                    ) &&
        //                    factionC.sel.cities.Count >= 2 &&
        //                    !DssRef.world.diplomacy.PositiveRelationWithPlayer(factionC.sel))
        //                {
        //                    available.Add(factionC.sel);

        //                    if (factionC.sel.cities.Count >= 4 &&
        //                        factionC.sel.mainCity != null &&
        //                        mapCenter.IntersectTilePoint(factionC.sel.mainCity.tilePos) &&
        //                        !factionC.sel.HasPlayerNeighbor())
        //                    {
        //                        perfectPosition.Add(factionC.sel);
        //                    }
        //                }

        //                if (DssRef.world.diplomacy.NegativeRelationWithPlayer(factionC.sel) ||
        //                    factionC.sel.diplomaticSide == DiplomaticSide.Dark)
        //                {
        //                    darkLordAllies.Add(factionC.sel);
        //                }
        //            }

        //            if (perfectPosition.Count > 0)
        //            {
        //                darkLordAvailableFactions = perfectPosition;
        //            }
        //            else
        //            {
        //                darkLordAvailableFactions = available;
        //            }

        //            break;

        //    }
        //}

        

        

       

        //public void onFactoryBuilt(City city)
        //{
        //    factories.Add(city);
        //}

        //public void onFactoryDestroyed(City city)
        //{
        //    factories.Remove(city);
        //    if (factories.Count == 0)
        //    {
        //        DssRef.settings.darkLordPlayer.factoriesLeft = 0;

        //        addStoryEvent(new List<AbsStoryEvent>{
        //            //new StoryEvent_FactoriesDestroyed(),
        //            new StoryEvent_DarkLordInPerson(),
        //            new StoryEvent_KillTheDarkLord() }, 
        //            true );

        //        //nextEvent = EventType.DarkLordInPerson;
        //        //Ref.update.AddSyncAction(new SyncAction1Arg<EventType>(RunNextEvent_synced, nextEvent));
        //    }
        //}

        //public void onDarkLordSpawn()
        //{
        //    var ev = mainStory.FirstOrDefault();
        //    if (ev != null)
        //    {
        //        if (ev.StoryEventType() != EventType.KillTheDarkLord)
        //        {
        //            addStoryEvent(new List<AbsStoryEvent>{
        //                new StoryEvent_KillTheDarkLord() 
        //            },
        //            true);
        //        }
        //    }

        //    //    if (nextEvent < EventType.KillTheDarkLord)
        //    //{
        //    //    nextEvent = EventType.KillTheDarkLord;

        //    //    foreach (var p in DssRef.state.localPlayers)
        //    //    {
        //    //        p.hud.messages.Add(DssRef.lang.EventMessage_FinalBattleTitle, DssRef.lang.EventMessage_FinalBattleText);
        //    //    }
        //    //}
        //}
        //public void onDarkLorDeath()
        //{

        //    if (mainStory.Count > 0)
        //    {
        //        victory(true);
        //    }
        //}
        public Faction findAttackingNeighborFaction(Faction defender)
        {
            var cities = defender.cities.toList(DssRef.world.cities);

            while (cities.Count > 0)
            {
                var city = arraylib.RandomListMemberPop(cities);

                if (city != null)
                {
                    CityCollection ncoll = city.Neighbors();
                    {
                        //EcsStaticArrayCounter neighbors = city.CityNeighbors();
                        //while (neighbors.Next(DssRef.world.cities, out City nCity))//foreach (var cindex in city.neighborCities)
                        foreach(var pnCity in ncoll.list)
                        {
                            City nCity = pnCity.City();
                            var otherfaction = nCity.pfaction.GetFaction();
                            if (DssRef.world.diplomacy.botMayStartWar(otherfaction, defender, 0))
                            {
                                return otherfaction;
                            }
                        }
                    } City.ReturnToPool(ncoll);
                        
                }
            }
            return null;
        }

        public Faction findFriendsToDefender(Faction attacker, Faction defender)
        {
            if (attacker != null && defender != null)
            {
                var cities = attacker.cities.toList(DssRef.world.cities);

                while (cities.Count > 0)
                {
                    var city = arraylib.RandomListMemberPop(cities);

                    if (city != null)
                    {
                        //foreach (var cindex in city.neighborCities)
                        CityCollection ncoll = city.Neighbors();
                        {
                            //    EcsStaticArrayCounter neighbors = city.CityNeighbors();
                            //while (neighbors.Next(DssRef.world.cities, out City nCity))//
                            //{
                            foreach (var pnCity in ncoll.list)
                            {
                                City nCity = pnCity.City();
                                var otherfaction = nCity.pfaction.GetFaction();
                                if (otherfaction != attacker && otherfaction != defender &&
                                    DssRef.world.diplomacy.GetRelation(nCity.pfaction, defender.pfaction).Relation >= RelationType.RelationType2_Good)
                                {
                                    return otherfaction;
                                }
                            }
                        }
                        City.ReturnToPool(ncoll);
                    }
                }
            }
            return null;
        }

        public Faction findAttackingNeighborFaction_keepExpanding(Faction defender)
        {
            //var cities = defender.cities.toList();
            bool[] factionsChecked = new bool[DssRef.world.factions.array.Length];
            List<Faction> factionsToCheck = new List<Faction>(8);
            factionsToCheck.Add(defender);
            factionsChecked[defender.myIndex] = true;

            while (factionsToCheck.Count > 0)
            {
                int checkIx = Math.Min(Ref.rnd.Int(factionsToCheck.Count), Ref.rnd.Int(factionsToCheck.Count));
                Faction check = arraylib.Pull(factionsToCheck, checkIx);

                var cities = check.cities.toList(DssRef.world.cities);

                while (cities.Count > 0)
                {
                    var city = arraylib.RandomListMemberPop(cities);

                    if (city != null)
                    {
                        CityCollection ncoll = city.Neighbors();
                        {
                            //    EcsStaticArrayCounter neighbors = city.CityNeighbors();
                            //while (neighbors.Next(DssRef.world.cities, out City nCity))//
                            //{
                            foreach (var pnCity in ncoll.list)
                            {
                                City nCity = pnCity.City();
                                if (nCity.pfaction != city.pfaction &&
                                nCity.pfaction.HasValue() &&
                                !factionsChecked[nCity.pfaction.factionIndex])
                                {
                                    var otherfaction = nCity.pfaction.GetFaction();
                                    if (DssRef.world.diplomacy.botMayStartWar(otherfaction, defender, 0))
                                    {
                                        return otherfaction;
                                    }
                                    else
                                    {
                                        factionsToCheck.Add(otherfaction);
                                        factionsChecked[nCity.pfaction.factionIndex] = true;
                                    }
                                }
                            }
                        }
                        City.ReturnToPool(ncoll);
                    }
                }
            }
            return null;
        }

        public bool botMayStartWar(Faction attacker, Faction defender)
        {
            if (attacker != null && defender != null)
            {
                if (attacker.armies.Count > 0)
                {
                    if (!attacker.player.mayAttackPlayer && 
                        (defender.player.IsLocalPlayer() || DssRef.world.diplomacy.InplayerAlliance(defender.pfaction)))
                    {
                        return false;
                    }

                    if (attacker.player.IsLocalPlayer())
                    {
                        return false;
                    }
                    if (defender.player.IsLocalPlayer())
                    {
                        if (attacker.militaryStrength < Math.Min(defender.militaryStrength * 0.25f, 6) ||
                            attacker.militaryStrength > defender.militaryStrength * 3f)
                        {
                            return false;
                        }
                    }
                    
                    var rel = DssRef.world.diplomacy.GetRelation(defender.pfaction, attacker.pfaction);
                    if (rel.Relation >= RelationType.RelationTypeN1_Enemies && rel.Relation <= RelationType.RelationType1_Peace)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public void onAllDarkCitiesDestroyed()
        {
            //if (mainStory.Count > 0)
            //{
                //if (DssRef.settings.darkLordPlayer.darkLordUnit == null)
                //{
                //    DssRef.achieve.UnlockAchievement(AchievementIndex.no_darklord);
                //}
                victory(VictoryType.DefeatBoss);
            //}
        }

        //public void onWorldDomination()
        //{
        //    victory( VictoryType.Domination);
        //}

        public void victory(VictoryType vType)
        {
            if (mainStory.Count > 0)
            {
                mainStory.Clear();
            }

            triggerGameEnd(GameEndReason.Victory, vType, null);
        }

        public void onPlayerEnterWar(Players.LocalPlayer player, Faction other, bool isAggressor)
        {
            if (isAggressor)
            {
                const int DelayReduceToSec = 10;

                if (other.factiontype != FactionType.Barbarians)
                {
                    mainStory.TryPeek(out var storyevent);
                    if (storyevent != null)
                    {
                        if (storyevent.RunWarManager() == false)
                        {
                            if (storyevent.triggerTime.length.seconds > DelayReduceToSec)
                            {
                                storyevent.triggerTime.start(DelayReduceToSec);
                            }
                        }
                    }
                }

                ++player.statistics.WarsStartedByYou;
            }
            else
            {
                ++player.statistics.WarsStartedByEnemy;

                if (player.firstAttacker.IsEmpty())
                { 
                    player.firstAttacker = other.pfaction;
                }
            }

            //if (isAggressor)
            //{
                Task.Run(() =>
                {
                    int wars = player.pfaction.GetFaction().CountWars(out _);
                    maxWarsJuggles = Math.Max(maxWarsJuggles, wars);
                });
            //}
        }

        public void onPlayerDeath()
        {
            if (DssRef.difficulty.setting_gameMode != GameModeMainType.Spectator)
            {
                foreach (var p in DssRef.state.localPlayers)
                {
                    if (p.pfaction.TryGetFaction(out var faction) && faction.isAlive)
                    {
                        return;
                    }
                }

                //new EndScene(GameEndReason.Defeat,  VictoryType.None);
                triggerGameEnd(GameEndReason.Defeat,  VictoryType.None, null);
            }
        }

        public void triggerGameEnd(GameEndReason endReason, VictoryType vType, MatchResult matchResult)
        {
            if (!gameHasEnded)
            {
                gameHasEnded = true;

                if (endReason == GameEndReason.Victory)
                {
                    new VictoryLeaderBoard(endReason, vType);
                }

                if (endReason != GameEndReason.TimesUp &&
                    DssRef.difficulty.TotalDifficulty() >= SurviveLeaderBoard.DifficultyTier1)
                {
                    new SurviveLeaderBoard(DssRef.time.TotalIngameTime());
                }

                new EndScene(endReason, vType, matchResult);

                new GameOverResult(endReason, vType, matchResult);

                if (!PlatformSettings.STEAM_DEMO &&
                    (endReason == GameEndReason.Victory || DssRef.time.TotalIngameTime().TotalHours > 10))
                {
                    if (!DssRef.storage.metaProgression.unlockedDangerousSettings)
                    {
                        DssRef.storage.metaProgression.unlockedDangerousSettings = true;

                    }
                }

                if (endReason == GameEndReason.Victory)
                {
                    DssRef.achieve.onVictory(vType);

                    int difficulty = Convert.ToInt32(DssRef.difficulty.TotalDifficulty() * 100);
                    switch (vType)
                    {
                        case VictoryType.DefeatBoss:
                            DssRef.storage.metaProgression.Act1_Victory_Boss.addVictory(difficulty);
                            break;
                        case VictoryType.Domination:
                            DssRef.storage.metaProgression.Act1_Victory_Domination.addVictory(difficulty);
                            break;
                        case VictoryType.WorldPeace:
                            DssRef.storage.metaProgression.Act1_Victory_WorldPeace.addVictory(difficulty);
                            break;

                    }
                }

                DssRef.storage.Save(null);
            }
        }

       

        AbsStoryEvent CreateEvent(EventType type)
        {
            switch (type)
            {
                case EventType.Tutorial:
                    return new StoryEvent_Tutorial();
                case EventType.AiDelay:
                    return new StoryEvent_AiDelay();
                case EventType.AiWarDelay:
                    return new StoryEvent_AiWarDelay();
                case EventType.FirstAttack:
                    return new StoryEvent_FirstAttack();
                case EventType.WarmanagerDelay:
                    return new StoryEvent_WarmanagerDelay();
                case EventType.Barbarians:
                    return new StoryEvent_Barbarians();
                case EventType.Mercenaries:
                    return new StoryEvent_Mercenaries();
                case EventType.Cohalition:
                    return new StoryEvent_Cohalition();
                case EventType.BossWarning:
                    return new StoryEvent_DarkLordWarning();
                case EventType.Boss:
                    return new StoryEvent_DarkLord();
                case EventType.DefeatTheBoss:
                    return new StoryEvent_DefeatTheBoss();

                case EventType.QuickMatch:
                    return new StoryEvent_QuickMatch();

                default:
#if DEBUG
                    throw new ArgumentOutOfRangeException(nameof(type), type, "Unhandled event type.");
#endif
                    return null;
            }
        }


    }


    enum VictoryType
    { 
        None = 0,
        DefeatBoss,
        WorldPeace,
        Domination,
        DarkSide,
        QuickMatchComplete,
    }

}
