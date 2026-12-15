using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using VikingEngine.Core.DSSWars.Work;
using VikingEngine.DSSWars.EntityComponent;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Resource;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.LootFest.GO.Gadgets;
using VikingEngine.ToGG.MoonFall;

namespace VikingEngine.DSSWars.Work
{
    class WorkerLimitMenu
    {
        static readonly List<float> DragButtonOptions = new List<float> { 10, 100 };

        const int MinLimit = 1;
        const int MaxLimit = 10_000;

        RichBoxContent content;
        City city;
        Faction faction;

        public WorkerLimitMenu(RichBoxContent content, City city, Faction faction)
        {
            this.content = content;
            this.city = city;
            this.faction = faction;
        }
        public void cityProfileHud(WorkPriorityType type, int resourceIndex)
        {
            workCountEdit(type, resourceIndex);
        }
        public void toHud(LocalPlayer player, ResourceGroupType tab)
        {
            var resources = ResourceLib.ResourceGroupList(tab);

            foreach (var item in resources)
            {

                IconName.Item(item, out SpriteName itemIcon, out string itemName);
                WorkPriority workPriority;

                //if (item == ItemResourceType.Food_G)
                //{
                //    lib.DoNothing();
                //}
                //GroupedResource groupedResource;
                var itemp = ItemPropertyColl.Get(item);
                listWork(itemp.work1);
                listWork(itemp.work2);


                void listWork( WorkPriorityType workPriorityType)
                {
                    if (workPriorityType != WorkPriorityType.NUM_NONE)
                    {
                        content.newLine();
                        BoolGetSet_Tag useLimitProperty;

                        if (city != null)
                        {
                            var prop = WorkPropertyColl.Get(workPriorityType);
                            if (prop.techRequirement == Core.DSSWars.XP.TechTree.TechNodeType.NUM_NONE ||
                                city.GetProgress(prop.techRequirement).points_bUnlocked_non_bComplete.Flag1)
                            {
                                workPriority = city.workTemplate.Get(workPriorityType);

                                useLimitProperty = (object tag, bool set, bool value) =>
                                {
                                    var res = city.workTemplate.Get(workPriorityType);

                                    if (set)
                                    {
                                        res.useWorkerCountLimit = value;

                                        city.workTemplate.Set(workPriorityType, res);
                                    }
                                    return res.useWorkerCountLimit;
                                };
                            }
                            else
                            {
                                return;
                            }
                        }
                        else
                        {
                            workPriority = faction.workTemplate.Get(workPriorityType);

                            useLimitProperty = (object tag, bool set, bool value) =>
                            {
                                var res = faction.workTemplate.Get(workPriorityType);

                                if (set)
                                {
                                    res.useWorkerCountLimit = value;

                                    faction.workTemplate.Set(workPriorityType, res);
                                }
                                return res.useWorkerCountLimit;
                            };
                        }

                        content.Add(new ArtCheckbox(new List<AbsRichBoxMember> {
                            new RbImage(itemIcon),
                            new RbSpace(0.5f),
                            new RbImage(SpriteName.WarsIcon_WorkQueueTotal) },
                            useLimitProperty, new RbTooltip((RichBoxContent content, object tag) =>
                            {
                                content.h1(DssRef.todoLang.Work_WorkerCount, HudLib.TitleColor_Head);
                                content.text(DssRef.todoLang.Work_WorkerCount_Description);

                                content.newParagraph();
                                content.Add(new RbSeperationLine());
                                ResourceLib.FullResourceInfo(faction, city, item, content);
                            })));

                        if (workPriority.useWorkerCountLimit)
                        {
                            workCountEdit(workPriorityType);
                        }
                        else
                        {
                            content.Add(new RbText(DssRef.lang.Hud_NoLimit));
                        }
                    }
                }

            }
        }

        void workCountEdit(WorkPriorityType type, int? profilePropertyIndex = null)
        {
            IntGetSetTag property;

            if (profilePropertyIndex.HasValue)
            {
                var res = DssRef.storage.cityProfileStorage.profiles.Sel().workProfiles.Array[profilePropertyIndex.Value].workPriority;
                
                property = (object tag, bool set, int value) =>
                {
                    if (set)
                    {
                        res.workerCountLimit = (ushort)value;
                        DssRef.storage.cityProfileStorage.profiles.SelRef().workProfiles.Array[profilePropertyIndex.Value].workPriority = res;
                    }
                    return res.workerCountLimit;
                };
            }
            else if (city != null)
            {
                
                property = (object tag, bool set, int value) =>
                {
                    var res = city.workTemplate.Get(type);
                    if (set)
                    {
                        res.workerCountLimit = (ushort)value;
                        city.workTemplate.SetWorkPriority(type, res);
                    }
                    return res.workerCountLimit;
                };
            }
            else
            {
                
                property = (object tag, bool set, int value) =>
                {
                    var res = city.workTemplate.Get(type);
                    if (set)
                    {
                        res.workerCountLimit = (ushort)value;
                        faction.workTemplate.SetWorkPriority(type, res);
                    }
                    return res.workerCountLimit;
                };
            }

            RbDragButton.RbDragButtonGroup(content, DragButtonOptions, new DragButtonSettings(MinLimit, MaxLimit, 1),
                property, true);
        }
    }
}
