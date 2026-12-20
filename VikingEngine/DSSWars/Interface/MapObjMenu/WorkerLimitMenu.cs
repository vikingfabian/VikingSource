using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using VikingEngine.Core.DSSWars.Work;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.EntityComponent;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Resource;
using VikingEngine.DSSWars.Work;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.LootFest.GO.Gadgets;
using VikingEngine.ToGG.HeroQuest.Data;


namespace VikingEngine.Core.DSSWars.Interface.MapObjMenu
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
            var workList = WorkLib.ViewOrder_Group_Work[(int)tab];
            //var resources = ResourceLib.ResourceGroupList(tab);
            
            foreach (var work in workList)
            {

                //IconName.Item(item, out SpriteName itemIcon, out string itemName);
                WorkPriority workPriority;

                //if (item == ItemResourceType.Food_G)
                //{
                //    lib.DoNothing();
                //}
                //GroupedResource groupedResource;
                //var itemp = ItemPropertyColl.Get(item);
                //listWork(itemp.work1);
                //listWork(itemp.work2);
listWork(work);

                void listWork( WorkPriorityType workPriorityType)
                {
                    if (workPriorityType != WorkPriorityType.NUM_NONE)
                    {
                        var prop = WorkPropertyColl.Get(work);

                        content.newLine();
                        BoolGetSet_Tag useLimitProperty;

                        if (city != null)
                        {
                            //var prop = WorkPropertyColl.Get(workPriorityType);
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

                        var checkBoxContent = new List<AbsRichBoxMember>(5);
                        checkBoxContent.Add(new RbImage(prop.icon1));
                        checkBoxContent.Add(new RbSpace(0.5f));
                        if (prop.icon2 != SpriteName.NO_IMAGE)
                        {
                            checkBoxContent.Add(new RbImage(prop.icon2));
                            checkBoxContent.Add(new RbSpace(0.5f));
                        }
                        checkBoxContent.Add(new RbImage(SpriteName.WarsIcon_WorkQueueTotal));

                        content.Add(new ArtCheckbox(
                            checkBoxContent,
                            useLimitProperty, new RbTooltip((RichBoxContent content, object tag) =>
                            {
                                content.h1(DssRef.todoLang.Work_WorkerCount, HudLib.TitleColor_Head);
                                content.text(DssRef.todoLang.Work_WorkerCount_Description);
                                
                                if (prop.relatedResource1 != ItemResourceType.NONE)
                                {
                                    content.newParagraph();
                                    content.Add(new RbSeperationLine());
                                    ResourceLib.FullResourceInfo(faction, city, prop.relatedResource1, content);
                                }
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
                var res = DssRef.storage.cityProfileStorage.profiles.Sel().workProfiles.array[profilePropertyIndex.Value].workPriority;
                
                property = (object tag, bool set, int value) =>
                {
                    if (set)
                    {
                        res.workerCountLimit = (ushort)value;
                        DssRef.storage.cityProfileStorage.profiles.SelRef().workProfiles.array[profilePropertyIndex.Value].workPriority = res;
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
