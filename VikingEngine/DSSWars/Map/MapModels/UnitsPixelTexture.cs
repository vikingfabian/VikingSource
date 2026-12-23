using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.DSSWars.GameObject;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using VikingEngine.DSSWars.GameObject.ObjectPointer;

namespace VikingEngine.DSSWars.Map.MapModels
{


    class UnitsPixelTexture: AbsMapPixelTexture
    {
        Color colorProfile1, colorProfile2;
        private bool firstClear = true;
        private int prevMinY = int.MaxValue;
        private int prevMaxY = -1;
        private int currMinY = int.MaxValue;
        private int currMaxY = -1;

        //Faction playerFaction;

        public UnitsPixelTexture(int playerIx) 
            :base(playerIx)
        {
            
            initTexture();
            //mapPlane.Y += 0.06f;
           
        }

        public void asynch_Begin()
        {
            if (firstClear)
            {
                texture.ClearPixelArray();
                firstClear = false;
                prevMinY = 0;
                prevMaxY = texture.Height - 1;
            }
            else if (prevMaxY >= prevMinY)
            {
                texture.ClearPixelRows(prevMinY, prevMaxY - prevMinY + 1);
            }
            currMinY = int.MaxValue;
            currMaxY = -1;
        }

        public void complete()
        {
            int uploadMinY = Math.Min(prevMinY, currMinY);
            int uploadMaxY = Math.Max(prevMaxY, currMaxY);
            prevMinY = currMinY;
            prevMaxY = currMaxY;

            if (uploadMaxY >= uploadMinY)
            {
                texture.ApplyPixelsToTextureRows(uploadMinY, uploadMaxY - uploadMinY + 1);
            }
            else
            {
                texture.FlushPendingUpload();
            }
        }

        //public override void Draw(int cameraIndex)
        //{
        //    base.Draw(cameraIndex);

        //}

        public void updateColorProfile(PFaction pfaction)
        {
            var playerPFaction = DssRef.state.localPlayers[playerIx].pfaction;

            if (DssRef.storage.minimapOptions.blackAndWhite)
            {
                if (pfaction == playerPFaction)
                {
                    colorProfile1 = Color.Green;
                    colorProfile2 = Color.LightGreen;
                }
                else
                {
                    var relation = DssRef.world.diplomacy.GetRefRelation_Safe(playerPFaction, pfaction).Relation;
                    if (relation <= RelationType.RelationTypeN1_Enemies)
                    {
                        colorProfile1 = Color.Red;
                        colorProfile2 = Color.DarkRed;
                    }
                    else if (relation >= RelationType.RelationType3_Ally)
                    {
                        colorProfile1 = Color.Blue;
                        colorProfile2 = Color.LightBlue;
                    }
                    else
                    {
                        colorProfile1 = Color.Gray;
                        colorProfile2 = Color.LightGray;
                    }
                }
            }
            else
            {
                if (pfaction.TryGetPlayer(out var player))
                {
                    colorProfile1 = player.profile.flag.col0_Main;
                    colorProfile2 = player.profile.flag.col1_Detail1;
                }
            }
            
        }


        public void asynch_AddArmy(Army army)
        {
            IntVector2 previousPos = IntVector2.NegativeOne;

            var groupsCounter = army.groups.counter();
            while (groupsCounter.Next())
            {
                if (previousPos != groupsCounter.sel.maptilePos)
                {
                    previousPos = groupsCounter.sel.maptilePos;
                    IntVector2 topleft =
                       WP.MaptileToSumTile(groupsCounter.sel.maptilePos);
                 

                    if (texture.InBound_TwoPixels(topleft))
                    {
                        int y0 = topleft.Y;
                        if (y0 < currMinY)
                        {
                            currMinY = y0;
                        }
                        if (y0 + 1 > currMaxY)
                        {
                            currMaxY = y0 + 1;
                        }

                        if (lib.IsEven(topleft.X + topleft.Y))
                        {
                            texture.SetTwoPixels(topleft, colorProfile1, colorProfile2);
                            topleft.Y++;
                            texture.SetTwoPixels(topleft, colorProfile2, colorProfile1);
                        }
                        else
                        {
                            texture.SetTwoPixels(topleft, colorProfile2, colorProfile1);
                            topleft.Y++;
                            texture.SetTwoPixels(topleft, colorProfile1, colorProfile2);
                        }
                    }
                }
                
            }
        }
    }
}
