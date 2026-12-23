using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Sentry;
using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using VikingEngine.Core.DSSWars.UserGeneratedContent;
using VikingEngine.Core.DSSWars.XP.TechTree;
using VikingEngine.Core.EngineSpace.HUD.RichMenu;
using VikingEngine.DataStream;
using VikingEngine.DebugExtensions;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Build;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.EntityComponent;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Map.Map2;
using VikingEngine.DSSWars.Resource;
using VikingEngine.DSSWars.UserGeneratedContent;
using VikingEngine.DSSWars.Work;
using VikingEngine.DSSWars.XP;
using VikingEngine.Graphics;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichMenu;
using VikingEngine.Network;
using VikingEngine.SteamWrapping;
using static VikingEngine.PJ.Bagatelle.BagatellePlayState;

namespace VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile
{

    
    

    class CityProfile
    {
        public Guid_8char id;
        public bool favorite, autoApply;
        public bool needsSave;
        public string workshopItem = null;
        public string name;
        public MapObjectTag tag;

        public List2<WorkProfile> workProfiles;
        public List2<ResourceProfile> resourceProfiles;
        public List2<BuidingProfile> buildProfiles;
        public List2<TechNodeType> research;
        

        public CityProfile()
        { 
            id = Guid_8char.NewId();
            name = "City profile_" + id.ToString();
        }

        public CityProfile Clone()
        {
            CityProfile clone = new CityProfile();
            clone.name = name + " " + DssRef.lang.Hud_Copy;
            clone.tag = tag;
            
            clone.workProfiles = new List2<WorkProfile>(workProfiles);
            clone.resourceProfiles = new List2<ResourceProfile>(resourceProfiles);
            clone.buildProfiles = new List2<BuidingProfile>(buildProfiles);
            clone.research = new List2<TechNodeType>(research);
            clone.needsSave = true;

            return clone;
        }

        public void NameEditEvent(string result, object tag)
        {
            if (string.IsNullOrEmpty( result ) == false)
            {
                name = result;
            }
        }

        public void applyToCity(City city)
        {
            if (workProfiles.HasValue())
            {
                foreach (var workProfile in workProfiles)
                {
                    workProfile.applyToCity(city);
                }
            }
            if (resourceProfiles.HasValue())
            {
                foreach (var resProfile in resourceProfiles)
                {
                    resProfile.applyToCity(city);
                }
            }
            if (buildProfiles.HasValue())
            {
                foreach (var buildProfile in buildProfiles)
                {
                    buildProfile.applyToCity(city);
                }
            }
            if (research.HasValue())
            {
                foreach (var node in research)
                {
                    city.ProfileSelectProgressNode(node);
                }
            }
        }

        public void write(System.IO.BinaryWriter w)
        {
            new SaveVersion(SaveGamestate.Version, SaveGamestate.SubVersion).write(w);

            id.write(w);
            StreamLib.WriteString2(w, name);
            tag.write(w);

            w.Write(workProfiles.Count);
            if (workProfiles.HasValue())
            {
                foreach (var m in workProfiles)
                {
                    m.write(w);
                }
            }

            w.Write(resourceProfiles.Count);
            if (resourceProfiles.HasValue())
            {
                foreach (var m in resourceProfiles)
                {
                    m.write(w);
                }
            }

            w.Write(buildProfiles.Count);
            if (buildProfiles.HasValue())
            {
                foreach (var m in buildProfiles)
                {
                    m.write(w);
                }
            }

            w.Write(research.Count);
            if (research.HasValue())
            {
                foreach (var m in research)
                {
                    w.Write((byte)m);
                }
            }

            Debug.WriteCheck(w);
        }
        public void read(System.IO.BinaryReader r)
        {
            SaveVersion version = new SaveVersion();
            version.read(r);

            id = Guid_8char.Read(r);
            name = StreamLib.ReadString2(r);
            tag.read(r);

            int workProfilesCount = r.ReadInt32();
            if (workProfilesCount > 0)
            {
                workProfiles = new List2<WorkProfile>(Math.Min(8, workProfilesCount));
                for (int i = 0; i < workProfilesCount; ++i)
                {
                    workProfiles.Add(new WorkProfile(r, version.sub));
                }
            }

            int resourceProfilesCount = r.ReadInt32();
            if (resourceProfilesCount > 0)
            {
                resourceProfiles = new List2<ResourceProfile>(Math.Min(8, resourceProfilesCount));
                for (int i = 0; i < resourceProfilesCount; ++i)
                {
                    resourceProfiles.Add(new ResourceProfile(r, version.sub));
                }
            }

            int buidingProfilesCount = r.ReadInt32();
            if (buidingProfilesCount > 0)
            {
                buildProfiles = new List2<BuidingProfile>(Math.Min(8, buidingProfilesCount));
                for (int i = 0; i < buidingProfilesCount; ++i)
                {
                    buildProfiles.Add(new BuidingProfile(r, version.sub));
                }
            }

            int researchCount = r.ReadInt32();
            if (researchCount > 0)
            { 
                research = new List2<TechNodeType>(Math.Min(4, researchCount));
                for (int i = 0; i < researchCount; ++i)
                {
                    research.Add((TechNodeType)r.ReadByte());
                }
            }

            Debug.ReadCheck(r);
        }

        public bool IsWorkshopItem => workshopItem != null;

    }

}
