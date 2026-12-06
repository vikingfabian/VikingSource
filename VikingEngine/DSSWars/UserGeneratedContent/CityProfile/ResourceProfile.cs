using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars.EntityComponent;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Resource;

namespace VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile
{
    struct ResourceProfile
    {
        public ItemResourceType resourceType;
        public GroupedResource resource;

        public bool bStockpile, bRequestDelivery;

        public ResourceProfile(ItemResourceType resourceType)
        {
            this.resourceType = resourceType;
            bStockpile = true;
        }
        public ResourceProfile(System.IO.BinaryReader r, int subversion)
        {
            read(r, subversion);
        }

        public void applyToCity(City city)
        {
            ref var cityresource = ref city.GetRefGroupedResource(ItemPropertyColl.Get(resourceType).cityResourceIndex);
            if (bStockpile)
            {
                cityresource.useStockLimit = resource.useStockLimit;
                cityresource.stockPileLimit = resource.stockPileLimit;
            }
            if (bRequestDelivery)
            {
                cityresource.requestDelivery = resource.requestDelivery;
            }
        }
        public void write(System.IO.BinaryWriter w)
        {
            w.Write((byte)resourceType);
            resource.writeNet(w);
            w.Write(bStockpile);
            w.Write(bRequestDelivery);
        }
        public void read(System.IO.BinaryReader r, int subversion)
        {
            resourceType = (ItemResourceType)r.ReadByte();
            resource.readNet(r);
            bStockpile = r.ReadBoolean();
            bRequestDelivery = r.ReadBoolean();
        }
    }


}
