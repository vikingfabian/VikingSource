using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Map.MapData;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Map.MapData;

namespace VikingEngine.DSSWars.Players.PlayerControls
{
    /// <summary>
    /// To be able to toggle between natural resources in a city region
    /// </summary>
    struct TerrainTypeSearch
    {
        int cityIx;
        Rectangle2 area;
        IntVector2 start;
        IntVector2 currentPos;
        MapTile1_1 terrainType;

        public TerrainTypeSearch()
        {
            cityIx = -1; 
        }

        public Vector3 FindNext(City city, MapTile1_1 terrainType)
        {
            bool newSearch = cityIx != city.myIndex ||
                !this.terrainType.EqualTerrain(terrainType);
            //city.maptilePos
            if (newSearch)
            {
                cityIx = city.myIndex;
                this.terrainType = terrainType;

                area = WP.SumTileToMaptileArea(city.citySumTileArea);

                currentPos = area.pos;
            }

            start = currentPos;

            do
            {
                if (DssRef.world.subTileGrid.TryGet(currentPos, out var subTile) && subTile.EqualTerrain(terrainType))
                {
                    if (DssRef.world.sumtileGrid.Get(WP.MaptileToSumTile(currentPos)).pcity.cityIndex == cityIx)
                    {                        
                        var result = WP.MaptileToWorldPosXZ(currentPos);
                        Next();
                        return result;
                    }
                }
            } while (Next());

            return city.position;
        }

        

        bool Next()
        {
            currentPos.X++;
            if (currentPos.X > area.Right)
            {
                currentPos.X = area.X;
                currentPos.Y++;
                if (currentPos.Y > area.Bottom)
                {
                    currentPos.Y = area.Y;
                }
            }

            return currentPos != start;
        }

    }
}
