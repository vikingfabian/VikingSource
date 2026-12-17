using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Interface;
using VikingEngine.DSSWars.Map;
using VikingEngine.DSSWars.Map.Path3;
using VikingEngine.Input;
using VikingEngine.LootFest.Players;
using VikingEngine.ToGG;

namespace VikingEngine.DSSWars.Players
{    

    class ArmyControls
    {
        LocalPlayer player;
        
        public bool newSquare = false;
  
        ArmyCollection collection;

        public ArmyControls(LocalPlayer player, ArmyCollection collection)
        {
            this.player = player;
            this.collection = collection;
           
            foreach (var item in collection.objects)
            {
                item.initControls(player);
            }

            newSquare = true;
        }

        public void update()
        {
            
            if (player.gameControls.map.onNewTile)
            {
                newSquare = true;
            }

            bool alive = false;

            foreach (var m in collection.objects)
            { 
                m.update();
                alive |= m.isAlive;
            }

            if (!alive)
            {
                player.gameControls.clearSelection();
                return;
            }

            if (player.gameControls.input.StopStart.DownEvent)
            {
                SoundLib.orderstop.Play();
                foreach (var m in collection.objects)
                {
                    if (m.isAlive)
                    {
                        m.army.haltMovement();
                    }
                }

            }
            
        }

        public void asynchPathUpdate(Path3Thread thread)
        {
            if (newSquare)
            {
                newSquare = false;

                lock (collection.objects)
                {
                    foreach (var m in collection.objects)
                    {
                        m.asynchUpdate(player, thread);
                    }
                }
            }
        }

        public void clearState()
        {
            //foreach (var m in collection.objects)
            //{
            //    m.pathVisuals.DeleteMe();
            //}
            collection.DeleteMembers(false);
        }

        public void moveOrderEffect()
        {
            foreach (var m in collection.objects)
            {
                if (m.isAlive)
                {
                    new PathFlashEffect(m.pathVisuals);
                    m.pathVisuals = new PathVisuals(player.playerData.localPlayerIndex);
                }
            }
                
        }

        public void mapExecute()
        {
            if (player.gameControls.map.armyMayAttackHoverObj())
            {
                var target = player.gameControls.map.hover.obj.RelatedMapObject();
               
                if (target != null)
                {
                    

                    if (DssRef.world.diplomacy.GetRelation(player.pfaction, target.pfaction).InWar())
                    {
                        mapExecuteAttack(target);
                    }
                    else
                    {
                        var tFaction = target.pfaction.GetFaction();
                        if (tFaction.player.IsRemotePlayer())
                        {
                            player.openPlayerToPlayerDisplay(tFaction.player.GetHumanPlayer());
                        }
                        else
                        { 
                            new PopMenu(player, new HUD.RichBox.RbAction1Arg<AbsMapObject>(mapExecuteAttack, target));
                        }
                    }
                    
                }
            }
            else
            {
                SoundLib.ordermove.Play();
                //int radius = 0;
                const float GroupSpacing = 1f;
                ForXYEdgeLoop nextPlacementLoop = new ForXYEdgeLoop(IntVector2.Zero);

                foreach (var m in collection.objects)
                {
                    if (m.isAlive)
                    {
                        bool continueLoop = nextPlacementLoop.Next();
                        if (!continueLoop)
                        {
                            nextPlacementLoop.ExpandRadius();
                        }
                        m.army.Ai_Order_MoveTo(VectorExt.AddXZ( player.gameControls.map.pointerPosWP, nextPlacementLoop.Position.Vec * GroupSpacing));
                        
                    }
                }

                moveOrderEffect();
            }
        }

        public void mapExecuteAttack(AbsMapObject target)
        {
            if (target != null)
            {
                SoundLib.ordermove.Play();
                foreach (var m in collection.objects)
                {
                    if (m.isAlive)
                    {
                        m.army.Order_Attack(target);
                    }
                }
            }

            moveOrderEffect();
        }
    }

   
}
