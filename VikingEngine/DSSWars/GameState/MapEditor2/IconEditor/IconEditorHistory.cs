using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars.Map.Map2;

namespace VikingEngine.DSSWars.GameState.MapEditor2.IconEditor
{
    
    class IconEditorHistory
    {
        const int RestoreLength = 32;
        List2_old<AbsRestorePoint> history = new List2_old<AbsRestorePoint>(RestoreLength);

        public void AddStorePoint(IconEditorScene scene)
        {
            AbsRestorePoint restorePoint;
            if (scene.generator.currentPass >= Map.Map2.Map2Pass.Icon)
            {
                restorePoint = new IconRestorePoint(scene);
            }
            else if (scene.generator.currentPass == Map.Map2.Map2Pass.NodeGrid)
            {
                restorePoint = new NodeRestorePoint(scene);
            }
            else
            {
                return;
            }

            history.Add(restorePoint);

            scene.display.menu.needRefresh = true;
        }

        public void undo(IconEditorScene scene)
        {
            if (history.Count > 0)
            {
                var restorePoint = history.RemoveLast();
                restorePoint.restore(scene);
            }
        }

        public bool CanUndo => history.Count > 0;
    }

    abstract class AbsRestorePoint
    {
        protected Map.Map2.Map2Pass pass;

        public AbsRestorePoint(IconEditorScene scene)
        { 
            pass = scene.generator.currentPass;
        }
        virtual public void restore(IconEditorScene scene)
        { 
            scene.generator.currentPass = pass;
        }
    }

    class NodeRestorePoint: AbsRestorePoint
    {
        public NodeMap nodeMap;

        public NodeRestorePoint(IconEditorScene scene)
            :base(scene)
        {
            nodeMap = scene.generator.nodeMap.CloneMe();
        }

        public override void restore(IconEditorScene scene)
        {
            base.restore(scene);
            if (scene.generator.nodeMap?.texture != null && scene.generator.nodeMap.texture != nodeMap?.texture)
            {
                Graphics.GpuResourceSync.Release(scene.generator.nodeMap.texture);
            }
            scene.generator.nodeMap = nodeMap;
        }
    }
    class IconRestorePoint: AbsRestorePoint
    {
        public IconWorldData iconWorldData;
        public IconRestorePoint(IconEditorScene scene)
            : base(scene)
        {
            iconWorldData = scene.generator.iconWorld.CloneMe();
        }
        public override void restore(IconEditorScene scene)
        {
            base.restore(scene);
            scene.generator.iconWorld = iconWorldData;
        }
    }
}
