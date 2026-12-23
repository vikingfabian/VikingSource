using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.Engine;
using VikingEngine.HUD.RichBox;
using VikingEngine.Sound;

namespace VikingEngine.HUD.RichBox
{

    public class RbSoundProfile
    {
        SoundContainerBase yes;
        SoundContainerBase no;

        public RbSoundProfile(SoundContainerBase yes, SoundContainerBase no = null)
        { 
            this.yes = yes;
            this.no = no;
        }

        public void play(bool enabled)
        {
            if (enabled)
            {
                yes.Play();
            }
            else
            {
                no?.Play();
            }
        }
    }


    public class RbSoundAction : AbsRbAction
    {
        public RbSoundAction(RbSoundType sound)
        {
            this.sound = sound;
        }

        public override void actionTrigger()
        {
            RbSoundSetup.Get(sound)?.play(enabled);
        }
    }

    public static class RbSoundSetup
    {
        public static RbSoundProfile Get(RbSoundType type)
        {
            switch (type)
            {
                case RbSoundType.Default:
                    return SoundLib.menu;
                default:
                    return null;
                case RbSoundType.Option:
                    return SoundLib.menuOption;
                case RbSoundType.Deselect:
                    return SoundLib.menuOptionDeselect;
                case RbSoundType.Tab:
                    return SoundLib.menutab;
                case RbSoundType.Back:
                    return SoundLib.menuBack;
                case RbSoundType.Expand:
                    return SoundLib.menuExpand;
                case RbSoundType.Buy:
                    return SoundLib.menuBuy;
                case RbSoundType.Copy:
                    return SoundLib.menuCopy;
                case RbSoundType.Paste:
                    return SoundLib.menuPaste;
                case RbSoundType.Start:
                    return SoundLib.menuStart;
                case RbSoundType.Stop:
                    return SoundLib.menuStop;
                case RbSoundType.Ping:
                    return SoundLib.menuPing;
            }
        }
    }

    public enum RbSoundType
    { 
        Default,
        Option,
        Deselect,
        Tab,
        Expand,
        Back,
        Buy,
        Copy,
        Paste,
        Start,
        Stop,
        Ping,
        NUM_NONE
    }
}
