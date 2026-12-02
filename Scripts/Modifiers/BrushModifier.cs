using System;
using Sabresaurus.SabreCSG;
using UnityEngine;
using Object = System.Object;

namespace SabreCSG.Modifiers
{
    
    
    [ExecuteInEditMode]
    public class BrushModifier : MonoBehaviour
    {
        private BrushBase brush = null;
        private CSGModelBase model = null;
        
        private void OnEnable()
        {
            brush = gameObject.GetComponent<BrushBase>();
            model = gameObject.GetComponent<CSGModelBase>();
            
            if (brush == null &&
                model == null)
                Destroy(this);
            
            brush?.AddModifier(this);
            Polygon poly;
        }

        private void OnDisable()
        {
            brush = gameObject.GetComponent<BrushBase>();
            model = gameObject.GetComponent<CSGModelBase>();
            
            brush?.RemoveModifier(this);
        }

        public virtual Polygon[] ApplyModifier(Polygon[] polygons)
        {
            return polygons;
        }
        
    }
}