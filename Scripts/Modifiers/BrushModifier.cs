using System;
using System.Collections.Generic;
using System.Linq;
using Sabresaurus.SabreCSG;
using UnityEngine;
using Object = System.Object;

namespace SabreCSG.Modifiers
{
    
    
    [ExecuteInEditMode]
    public class BrushModifier : MonoBehaviour
    {
        private void OnEnable()
        {
            var brush = gameObject.GetComponent<BrushBase>();
            var model = gameObject.GetComponent<CSGModelBase>();
            
            if (brush == null &&
                model == null)
                Destroy(this);
            
            if (brush)
            {
                brush.AddModifier(this);
                foreach (var cache in brush.caches)
                {
                    cache.shouldBuildVisual = true;
                    cache.SetUnbuilt();
                }
            }
        }

        private void OnDisable()
        {
            var brush = gameObject.GetComponent<BrushBase>();
            var model = gameObject.GetComponent<CSGModelBase>();
            
            if (brush)
            {
                brush.RemoveModifier(this);
                foreach (var cache in brush.caches)
                {
                    cache.shouldBuildVisual = true;
                    cache.SetUnbuilt();
                }
            }
        }

        public virtual List<Polygon> ApplyModifier(List<Polygon> polygons)
        {
            return polygons;
        }
        
    }
}