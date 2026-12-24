using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sabresaurus.SabreCSG
{
    /// <summary>
    /// Container for information usually held by a Transform
    /// </summary>
    [Serializable]
    public struct BrushTransformCache
    {
        public Vector3 LocalPosition;
        public Quaternion LocalRotation;
        public Vector3 BrushScale;
        public Transform Parent;
        public int SiblingIndex;

        public BrushTransformCache (Brush sourceBrush)
        {
            this.LocalPosition = sourceBrush.transform.localPosition;
            this.LocalRotation = sourceBrush.transform.localRotation;
            this.BrushScale = sourceBrush.GetBounds().size;
            this.Parent = sourceBrush.transform.parent;
            this.SiblingIndex = sourceBrush.transform.GetSiblingIndex();
        }

        public bool SetFromTransform(Brush sourceBrush, bool ignoreSiblingChange = false)
        {
            bool changed = false;

            if(this.LocalPosition != sourceBrush.transform.localPosition)
            {
                this.LocalPosition = sourceBrush.transform.localPosition;
                changed = true;
            }

            if(this.LocalRotation != sourceBrush.transform.localRotation)
            {
                this.LocalRotation = sourceBrush.transform.localRotation;
                changed = true;
            }

            Vector3 size = sourceBrush.GetBounds().size;
            if(this.BrushScale != size)
            {
                this.BrushScale = size;
                changed = true;
            }

            if(this.Parent != sourceBrush.transform.parent)
            {
                this.Parent = sourceBrush.transform.parent;
                changed = true;
            }

            if(this.SiblingIndex != sourceBrush.transform.GetSiblingIndex() 
               && !ignoreSiblingChange)
            {
                this.SiblingIndex = sourceBrush.transform.GetSiblingIndex();
                changed = true;
            }

            return changed;
        }
    }
}