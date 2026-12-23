using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.Engine;
using VikingEngine.HUD.RichBox;

namespace VikingEngine.DSSWars.Players
{
    class SouthHaraStartAi : AbsInGameUpdateable
    {
        Faction faction;
        Time nextCheck = new Time(8, TimeUnit.Seconds);
        bool messageDone = false;

        public SouthHaraStartAi(Faction faction) 
            :base(true)
        { 
            this.faction = faction;        
        }

        public override void Time_Update(float time_ms)
        {
            if (nextCheck.CountDown(time_ms))
            {
                nextCheck.Seconds = 2;

                if (faction.HasZeroUnits())
                {
                    DeleteMe();
                }

                var armiesC = faction.armies.counter();
                while (armiesC.Next())
                {
                    if (!messageDone &&
                            armiesC.sel.walkGoal.SideLength(armiesC.sel.maptilePos) <= 80)
                    {                       
                         DssRef.state.LocalHost().hud.messages.Add(DssRef.lang.EventMessage_HaraMercenaryTitle, DssRef.lang.EventMessage_HaraMercenaryText, SoundLib.storyDramaticEvent);
                        
                        messageDone = true;
                    }

                    if (/*armiesC.sel.InBattle() ||*/
                        armiesC.sel.IdleObjective())
                    {
                        complete();
                    }
                }
            }
        }

        void complete()
        {
            faction.player.GetAiPlayer().nextDecisionTimer.Seconds = 5;
            faction.money.copper = 2000000;
            faction.hasDeserters = true;
            DeleteMe();
        }
    }
}
