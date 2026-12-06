using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.DataStream;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Interface.MapObjMenu;
using VikingEngine.HUD.RichBox;


namespace VikingEngine.DSSWars.Data
{
    class SaveGamestate : AbsUpdateable, IStreamIOCallback
    {
        public const int Version = 14;
        public const int SubVersion = 155;

        MemoryStreamHandler memoryStream = new MemoryStreamHandler();
        MemoryStreamHandler metamemoryStream = new MemoryStreamHandler();
        Texture2D icon;

        bool dataReady = false;
        bool metaReady = false;
        public bool complete = false;
        ObjectPointerCollection pointers;
        SaveStateMeta meta;
        public WorldData worldData;
        public static int MainProgress = 0, LoopProgress = 0;
        public SaveGamestate(SaveStateMeta meta)
             : base(false)
        {
            this.meta = meta;    
        }

        public void save()
        {
            if (Ref.steam.statsInitialized)
            {
                Ref.steam.stats.upload();
            }

            AddToUpdateList();

            Task.Factory.StartNew(() =>
            {
                try
                {
                    var w = memoryStream.GetWriter();
                    writeGameState(w);

                    dataReady = true;
                }
                catch (Exception e)
                {
                    DebugExtensions.BlueScreen.ThreadException = e;
                }
            });
            Task.Factory.StartNew(() =>
            {
                try
                {
                    var w = metamemoryStream.GetWriter();
                    meta.write(w);

                    metaReady = true;
                }
                catch (Exception e)
                {
                    DebugExtensions.BlueScreen.ThreadException = e;
                }
            });

            icon = Ref.draw.ShrinkTexture( Color.Transparent, DssRef.state.LocalHost().minimapPixelTexture.texture, 720, 512, DssRef.state.LocalHost().unitsPixelTexture.texture);

            //iconReady = true;
            
        }

        public void load()
        {
            DssRef.difficulty.setting_gameMode = meta.gameMode;
            DssRef.state.importedWorld = meta.importedWorld;
            meta.Path(out FilePath path, out FilePath metapath, out FilePath iconPath);
            DataStream.BeginReadWrite.BinaryIO(false, path, null, readGameState, this, true);
        }

        public void SaveComplete(bool save, int player, bool completed, byte[] value)
        {
            //TODO error handling
            if (save == false)
            {
                pointers?.SetPointer();
            }

            complete = true;
        }

        public void writeNet(System.IO.BinaryWriter w)
        {
            meta.worldmeta.writeNet(w);
            DssRef.world.writeNet(w);

            w.Write(Ref.TotalGameTimeSec);
        }
        public void readNet(System.IO.BinaryReader r)
        {
            worldData = new WorldData();
            meta.worldmeta = new WorldMetaData();
            meta.worldmeta.readNet(r);
            worldData.readNet(r);
            worldData.metaData = meta.worldmeta;
            DssRef.world = worldData;

            Ref.TotalGameTimeSec = r.ReadSingle();
        }

        public void writeGameState(System.IO.BinaryWriter w)
        {
            MainProgress = 0; LoopProgress = 0;
            new SaveVersion(Version, SubVersion).write(w); MainProgress++;

            //META
            meta.write(w); MainProgress++;
            Debug.WriteCheck(w);

            //WORLD

            DssRef.world.writeMapFile(w); MainProgress++;

            //STATE

            DssRef.storage.writeGameSetup(w); MainProgress++;
            Debug.WriteCheck(w);
            DssRef.settings.writeGameState(w); MainProgress++;
            Debug.WriteCheck(w);
            DssRef.world.writeGameState(w); MainProgress++;
            Debug.WriteCheck(w);
            DssRef.state.playstate().writeGameState(w); MainProgress++;
        }        

        public void readGameState(System.IO.BinaryReader r)
        {
            pointers = new ObjectPointerCollection();

            SaveVersion version = new SaveVersion();
            version.read(r);

            //META            
            meta.read(r);
            Debug.ReadCheck(r);
            
            //WORLD
            worldData = new WorldData();
            
            worldData.metaData = meta.worldmeta;
            worldData.readMapFile(r);
            DssRef.world = worldData;
            

            DssRef.state.playstate().initGameState(false, pointers);
            

            //STATE
            
            DssRef.storage.readGameSetup(r);
            

            MapObjMenu.InitGame();
            Debug.ReadCheck(r);
            DssRef.settings.readGameState(r, version.sub, pointers);
            Debug.ReadCheck(r);
            DssRef.world.readGameState(r, version.sub, pointers);
            Debug.ReadCheck(r);
            DssRef.time.setTotalTime(meta.playTime);
            DssRef.state.playstate().readGameState(r, version.sub, pointers);

            //Clean up
            DssRef.state.events.loadCleanup();
           
        }

        public override void Time_Update(float time_ms)
        {
            if (dataReady && metaReady)
            { 
                dataReady = false;
                metaReady = false;
                meta.Path(out FilePath path, out FilePath metapath, out FilePath iconPath);
                
                System.IO.Directory.CreateDirectory(path.CompleteDirectory);

                new WriteByteArray(path, memoryStream, this);
                new WriteByteArray(metapath, metamemoryStream, this);
                StreamLib.saveTextureAsPNG(icon, iconPath);
            }
        }

    }

    class ObjectPointerCollection
    {
        public List<Faction>[] oldFactionTypes;

        public List<AbsObjectPointer> pointers = new List<AbsObjectPointer>();

        public void SetPointer()
        {
            foreach (var m in pointers)
            { 
                m.SetPointer(true);
            }
        }
    }

    abstract class AbsObjectPointer
    {
        public AbsGameObject pointer;
        GameObjectType gameObjectType;
        int factionIndex;
        int id;

        public void WriteObjectPointer(System.IO.BinaryWriter w, AbsGameObject gameObject)
        {
            if (gameObject == null)
            {
                w.Write((byte)GameObjectType.NONE);
            }
            else
            {
                var type = gameObject.gameobjectType();
                w.Write((byte)type);
                switch (type)
                {
                    case GameObjectType.Army:
                        writeFaction(w, gameObject.pfaction.GetFaction());
                        w.Write((ushort)gameObject.GetArmy().id);
                        break;
                    case GameObjectType.City:
                        w.Write((ushort)gameObject.GetCity().myIndex);
                        break;
                }
            }
        }

        public void ReadObjectPointer(System.IO.BinaryReader r)
        {
            gameObjectType = (GameObjectType)r.ReadByte();
            switch (gameObjectType)
            {
                case GameObjectType.NONE:
                    pointer = null;
                    return;
                case GameObjectType.Army:
                    factionIndex = readFaction(r);
                    id = r.ReadUInt16();
                    break;
                case GameObjectType.City:
                    id = r.ReadUInt16();
                    break;
            }
        }

        protected Faction GetFaction()
        {
           return DssRef.world.faction(factionIndex);
        }

        protected AbsGameObject GetObject()
        {
            switch (gameObjectType)
            {
                case GameObjectType.Army:
                    var faction = GetFaction();
                    if (faction != null)
                    {
                        var armiesC = faction.armies.counter();
                        while (armiesC.Next())
                        {
                            if (armiesC.sel.id == id)
                            {
                                return armiesC.sel;
                            }
                        }
                    }
                    break;
                case GameObjectType.City:
                    return DssRef.world.cities.GetIndex_Safe(id);
            }

            //throw new Exception("GetObject from Pointer");
            return null;
        }

        public void writeFaction(System.IO.BinaryWriter w, Faction faction)
        {
            if (faction != null)
            {
                w.Write((ushort)faction.myIndex);
            }
            else
            {
                w.Write(ushort.MaxValue);
            }
        }

        public int readFaction(System.IO.BinaryReader r)
        {
            return r.ReadUInt16();
        }

        abstract public void SetPointer(bool localAction);
    }

    class ArmyAttackObjectPointer: AbsObjectPointer
    {
        Army army;
        bool teleport;

        public ArmyAttackObjectPointer(System.IO.BinaryWriter w, AbsGameObject target)
        {
            //if (target != null)
            //{
                WriteObjectPointer(w, target);
            //}
        }

        public ArmyAttackObjectPointer(BinaryReader r, Army army, bool teleport)
        {
            this.army = army;
            this.teleport = teleport;
            ReadObjectPointer(r);
        }

        public override void SetPointer(bool localAction)
        {
            var target = (AbsMapObject)GetObject();

            if (target != null)
            {
                if (teleport)
                {
                    army.Order_Attack_Setup(target, true);
                }
                else
                {
                    army.Order_Attack(target);
                }
            }
        }
    }

    struct SaveVersion
    {
        public int major;
        public int sub;

        public SaveVersion(int main, int sub)
        { 
            this.major = main;
            this.sub = sub;
        }

        public void write(System.IO.BinaryWriter w)
        {
            w.Write(major);
            w.Write(sub);
        }

        public void read(System.IO.BinaryReader r)
        {
            major = r.ReadInt32();
            sub = r.ReadInt32();
        }
    }
}
