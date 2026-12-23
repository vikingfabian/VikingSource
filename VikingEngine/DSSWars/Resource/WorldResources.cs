using Microsoft.Xna.Framework;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.DSSWars.Map.MapProcess;
using VikingEngine.HUD.RichBox;

namespace VikingEngine.DSSWars.Resource
{
    class WorldResources
    {
        SpottedArray<ResourceChunk> resourceRegister = new SpottedArray<ResourceChunk>(4096);
        SpottedArrayCounter_Resource registerCounter;

        TerrainContent terrainContent = new TerrainContent();
        public ConcurrentQueue<EditSubTile> editSubTiles = new ConcurrentQueue<EditSubTile>();
        public ConcurrentQueue<AbsRbAction> editSubTilesActionQueue = new ConcurrentQueue<AbsRbAction>();
        public WorldResources()
        {
            registerCounter = new SpottedArrayCounter_Resource(resourceRegister);
            registerCounter.Add(ResourceChunk.Empty);
        }

        public void writeGameState(System.IO.BinaryWriter w)
        {
            w.Write(resourceRegister.array.Length);
            for (int i = 0; i < resourceRegister.array.Length; i++)
            {
                resourceRegister.array[i].writeGameState(w);
            }
        }
        public void readGameState(System.IO.BinaryReader r, int subversion)
        {
            int length = r.ReadInt32();
            resourceRegister = new SpottedArray<ResourceChunk>(length);
            registerCounter = new SpottedArrayCounter_Resource(resourceRegister);
            for (int i = 0; i < length; i++)
            {
                ResourceChunk chunk = new ResourceChunk();
                chunk.readGameState(r, subversion);
                resourceRegister.array[i] = chunk;
            }
        }
        //int addNew(ItemResource resource)
        //{
        //    ResourceChunk newChunk = ResourceChunk.Empty;
        //    newChunk.Add(resource);

        //    var index = registerCounter.Add(newChunk);
        //    return index;
        //}

        public void addItem(ItemResource resource, ref int collIndex)
        {
            if (collIndex <= 0)
            {
                ResourceChunk newChunk = ResourceChunk.Empty;
                newChunk.Add(resource);

                collIndex = registerCounter.Add(newChunk);
            }
            else
            {
                resourceRegister.adjustMinimumLength(collIndex +1);

                var chunk = resourceRegister.array[collIndex];
                chunk.Add(resource);
                resourceRegister.array[collIndex] = chunk;
            }
        }
        public void addItem(ResourceChunk chunk, ref int collIndex)
        {
            if (collIndex <= 0)
            {
                collIndex = registerCounter.Add(chunk);
            }
            else
            {
                resourceRegister.adjustMinimumLength(collIndex + 1);

                //var chunk = resourceRegister.array[collIndex];
                //chunk.Add(resource);
                resourceRegister.array[collIndex] = chunk;
            }
        }

        public ResourceChunk get(int index)
        {
            if (index < resourceRegister.array.Length)
            {
                return resourceRegister.array[index];
            }
            return ResourceChunk.Empty;
        }

        public void update(int index, ref ResourceChunk resourceChunk)
        {
            resourceRegister.array[index] = resourceChunk;
        }

        public void asyncGrowUpdate()
        {           

            ForXYLoop loop = new ForXYLoop(DssRef.world.subTileGrid.Size);

            while (loop.Next())
            {
                while (editSubTiles.TryDequeue(out var edit))
                {
                    edit.ExecuteEdit();
                }

                ref var subtile = ref DssRef.world.subTileGrid.GetRef(loop.Position);


                //if (subtile.mainTerrain == TerrainMainType.Foil)
                //{
                    terrainContent.asyncTerrainGrowthAndProduce(loop.Position, ref subtile);
                //}
                //else if (subtile.mainTerrain == TerrainMainType.Building)
                //{
                //    terrainContent.asyncCityProduce(loop.Position, ref subtile);
                //}
            }
        }

        public void asyncEditTiles()
        {
            while (editSubTiles.TryDequeue(out var edit))
            {
                edit.ExecuteEdit();
            }

            while (editSubTilesActionQueue.TryDequeue(out var action))
            {
                action.actionTrigger();
            }
        }

    }
}
