using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Graphics;
using VikingEngine.HUD.RichBox;

namespace VikingEngine.HUD.RichBox.Artistic
{
    public enum RbButtonStyle
    { 
        SuperPrimary,
        Primary,
        Secondary,
        GodPower,
        Outline,
        GoldOutline,
        CheckBox,
        OptionSelected,
        OptionNotSelected,
        ToggleSelected,
        ToggleNotSelected,
        DropDownSelected,
        DropDownNotSelected,
        TabSelected,
        TabNotSelected,
        SubTabSelected,
        SubTabNotSelected,
        HoverArea,

        Filter,
        FilterSelected,
        ListItem,
        Module,
        TechHover,
        TechSelect,
    }

    public class ArtButton : AbsRbButton
    {
        public static readonly Color MouseDownCol = Color.LightGray;
        protected RbButtonStyle buttonStyle;
        protected HUD.NineSplitAreaTexture texture;
        public ArtButton()
        { }

        public ArtButton(RbButtonStyle buttonStyle, List<AbsRichBoxMember> content, AbsRbAction click, AbsRbAction enter = null, bool enabled = true)
        {
            this.buttonStyle = buttonStyle;
            this.content = content;
            this.click = click;
            this.enter = enter;
            if (this.click != null)
            {
                this.click.enabled = enabled;
            }
            this.enabled = enabled;
        }

        override protected void createBackground(RichBoxGroup group, VectorRect area, ImageLayers layer)
        {
            NineSplitSettings textureSett;
            switch (buttonStyle)
            { 
                default:
                    textureSett = group.settings.artPrimaryButtonTex;
                    break;
                case RbButtonStyle.CheckBox:
                    textureSett = group.settings.artCheckButtonTex;
                    break;
                case RbButtonStyle.SuperPrimary:
                    textureSett = group.settings.artSuperPrimaryButtonTex;
                    break;
                case RbButtonStyle.Secondary:
                    textureSett = group.settings.artSecondaryButtonTex;
                    break;
                case RbButtonStyle.GodPower:
                    textureSett = group.settings.artGodPowerButtonTex;
                    break;
                case RbButtonStyle.Outline:
                    textureSett = group.settings.artOutlineButtonTex;
                    break;
                case RbButtonStyle.GoldOutline:
                    textureSett = group.settings.artGoldOutlineButtonTex;
                    break;
                case RbButtonStyle.OptionSelected:
                    textureSett = group.settings.artOptionButtonTex;
                    break;
                case RbButtonStyle.OptionNotSelected:
                    textureSett = group.settings.artOptionButtonTex.Selected(false);
                    break;
                case RbButtonStyle.ToggleSelected:
                    textureSett = group.settings.artToggleButtonTex;
                    break;
                case RbButtonStyle.ToggleNotSelected:
                    textureSett = group.settings.artToggleButtonTex.Selected(false);
                    break;
                case RbButtonStyle.DropDownSelected:
                    textureSett = group.settings.artDropDownButtonTex;
                    break;
                case RbButtonStyle.DropDownNotSelected:
                    textureSett = group.settings.artDropDownButtonTex.Selected(false);
                    break;
                case RbButtonStyle.TabSelected:
                    textureSett = group.settings.artTabTex;
                    break;
                case RbButtonStyle.TabNotSelected:
                    textureSett = group.settings.artTabTex.Selected(false);
                    break;
                case RbButtonStyle.SubTabSelected:
                    textureSett = group.settings.artSubTabTex;
                    break;
                case RbButtonStyle.SubTabNotSelected:
                    textureSett = group.settings.artSubTabTex.Selected(false);
                    break;
                case RbButtonStyle.HoverArea:
                    textureSett = group.settings.artHoverAreaTex;
                    break;
                case RbButtonStyle.FilterSelected:
                    textureSett = group.settings.artFilterButtonTex;
                    break;
                case RbButtonStyle.Filter:
                    textureSett = group.settings.artFilterButtonTex.Selected(false);
                    break;
                case RbButtonStyle.Module:
                    textureSett = group.settings.Module;
                    break;
                case RbButtonStyle.ListItem:
                    textureSett = group.settings.ListItem;
                    break;
                case RbButtonStyle.TechSelect:
                    textureSett = group.settings.TechSelect;
                    break;
                case RbButtonStyle.TechHover:
                    textureSett = group.settings.TechHover;
                    break;

            }
            texture = new HUD.NineSplitAreaTexture(textureSett.Enabled(enabled), area, layer + 1);

            group.images.AddRange(texture.images);
        }

        override public void setGroupSelectionColor(RichBoxSettings settings, bool selected)
        {
            if (!selected)
            {
                //overrideBgColor = settings.buttonSecondary.BgColor;
            }
        }
        override public VectorRect area()
        {
            return texture.GetAreaAdjusted();
        }

        public override void clickAnimation(bool keyDown)
        {
            base.clickAnimation(keyDown);

            Color toCol = keyDown? MouseDownCol : Color.White;
            foreach (var img in texture.images)
            { 
                img.Color = toCol;
            }
        }

        override public bool UseButtonContentSettings()
        {
            return buttonStyle != RbButtonStyle.HoverArea && buttonStyle != RbButtonStyle.Outline;
        }
    }
}
