using Lockstep.Collision;
using UnityEngine;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSSelectableComponent))]
    [LSEntitySystemOf(typeof(LSSelectableComponent))]
    [FriendOf(typeof(LSSelectableComponent))]
    public static partial class LSSelectableComponentSystem
    {
        [EntitySystem]
        private static void Awake(this LSSelectableComponent self, int type)
        {
          
            self.Type = (LSSelectableComponent.SelectType)type;
        }

        [EntitySystem]
        private static void Destroy(this LSSelectableComponent self)
        {
            self.SelectMark = null;
        }

        public static void Select(this LSSelectableComponent self)
        {
            if (self.IsSelected)
            {
                return;
            }
            self.IsSelected = true;
            if (self.SelectMark != null)
            {
                self.SelectMark.SetActive(true);
            }
        }

        public static void Deselect(this LSSelectableComponent self)
        {
            if (!self.IsSelected)
            {
                return;
            }
            self.IsSelected = false;
            if (self.SelectMark != null)
            {
                self.SelectMark.SetActive(false);
            }
        }

        [LSEntitySystem]
        private static void LSRollback(this LSSelectableComponent self)
        {
            self.Deselect();
        }
    }
}
