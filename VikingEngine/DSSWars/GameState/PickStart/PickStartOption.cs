using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Design;
using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.ObjectPointer;

namespace VikingEngine.Core.DSSWars.GameState.PickStart
{
    class PickStartOption
    {
        Graphics.RectangleLines rectangleImage;
        Vector2 percCenter;

        public City city;

        public PickStartOption(Vector2 percCenter, City city)
        {
            this.percCenter = percCenter;
            this.city = city;

            rectangleImage = new Graphics.RectangleLines(new VectorRect(Vector2.Zero,
                Engine.Screen.IconSizeV2), 2, 0, ImageLayers.Lay6);
        }

        public void update(VectorRect area, out bool mouseOver)
        {
            mouseOver = rectangleImage.rectangle.IntersectPoint(Input.Mouse.Position);
            rectangleImage.thickness = mouseOver ? 4 : 2;
            rectangleImage.rectangle.Position = area.PercentToPosition(percCenter) - rectangleImage.rectangle.Size * 0.5f;
            rectangleImage.Refresh();            
        }


    }
}
