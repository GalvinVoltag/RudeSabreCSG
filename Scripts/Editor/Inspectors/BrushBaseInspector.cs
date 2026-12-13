using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SabreCSG.Modifiers;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI.Extensions;
using Object = UnityEngine.Object;

namespace Sabresaurus.SabreCSG
{
	[CanEditMultipleObjects]
	public class BrushBaseInspector : Editor
	{
		protected virtual void OnEnable ()
        {
            if (BrushTarget == null)
            {
                modifierListReorderable = null;
                return;
            }


            modifierListReorderable = new UnityEditorInternal.ReorderableList(BrushTarget.modifiers, typeof(BrushModifier), true, true, true, true);
            modifierListReorderable.drawHeaderCallback = rect => EditorGUI.LabelField(rect, "modifiers");
            modifierListReorderable.elementHeightCallback = i =>
                EditorGUIUtility.singleLineHeight + BrushTarget.modifiers[i].GUIHeight + 8;
            
            modifierListReorderable.drawElementCallback = (Rect rect, int index, bool isActive, bool isFocused) =>
            {
                if (BrushTarget.modifiers[index] != null)
                    BrushTarget.modifiers[index].DrawModifierGUI(new Rect(rect.x, rect.y, rect.width, BrushTarget.modifiers[index].GUIHeight));
            };

            modifierListReorderable.onAddDropdownCallback = (buttonRect, _) =>
            {
                GenericMenu menu = new GenericMenu();
                foreach (var type in TypeCache.GetTypesDerivedFrom<BrushModifier>())
                {
                    if (type.IsAbstract) continue;
                    menu.AddItem(new GUIContent(type.Name), false, () =>
                    {
                        BrushTarget.AddModifier((BrushModifier)Activator.CreateInstance(type));
                    });
                    menu.DropDown(buttonRect);
                    EditorUtility.SetDirty(BrushTarget);
                }
            };



        }

		protected BrushBase BrushTarget
		{
			get
			{
				return (BrushBase)target;
			}
		}

		protected BrushBase[] BrushTargets
		{
			get
			{
				return System.Array.ConvertAll(targets, item => (BrushBase)item);
			}
		}

        /// <summary>
        /// Whether to show the group editor in the inspector.
        /// </summary>
        protected virtual bool ShowGroupInspector { get { return true; } }

        /// <summary>
        /// Implement this function to make a custom inspector.
        /// </summary>
        public virtual void DoInspectorGUI()
        {

        }

        private UnityEditorInternal.ReorderableList modifierListReorderable;
        private Vector2 scrollVector;
        
        public sealed override void OnInspectorGUI()
		{
            // group editing:
            if (ShowGroupInspector)
            {
                using (new NamedVerticalScope("Group"))
                {
                    GUILayout.BeginHorizontal();

                    // find whether we are currently inside of a group:
                    GroupBrush group = null;
                    if (BrushTarget.transform.parent)
                        group = BrushTarget.transform.parent.GetComponent<GroupBrush>();

                    // we are in a group:
                    if (group != null)
                    {
                        if (GUILayout.Button("Select Group"))
                        {
                            // select the group.
                            Selection.objects = new Object[] { BrushTarget.transform.parent.gameObject };
                        }
                    }

                    if (GUILayout.Button("Create Group"))
                    {
                        // create a group.
                        TransformHelper.GroupSelection();
                    }

                    GUILayout.EndHorizontal();
                }
            }

            // volume editing:
            if (BrushTargets.Any(b => b.Mode == CSGMode.Volume))
            {
                using (NamedVerticalScope scope = new NamedVerticalScope("Volume"))
                {
                    scope.WikiLink = "Brush-Volumes";

                    // find all of the volume types in the project:
                    List<System.Type> volumeTypes = Volume.FindAllInAssembly();
                    if (volumeTypes.Count == 0)
                    {
                        EditorGUILayout.LabelField("No volume types could be found!");
                    }
                    else
                    {
                        // find all of the volume brushes that are currently selected.
                        BrushBase[] volumeBrushes = BrushTargets.Where(b => b.Mode == CSGMode.Volume).ToArray();
                        BrushBase volumeTarget = volumeBrushes.Contains(BrushTarget) ? BrushTarget : volumeBrushes.Last();

                        // make sure all volume brushes are of the same type (for multi-editing).
                        System.Type brushTargetVolumeType = volumeTarget.Volume ? volumeTarget.Volume.GetType() : null;
                        if (volumeBrushes.Length > 1 && !volumeBrushes.All(b => b.Volume.GetType() == brushTargetVolumeType))
                        {
                            EditorGUILayout.LabelField("Cannot multi-edit volumes of different types!");
                        }
                        else
                        {
                            // let the user pick a volume type:
                            int selected = 0;
                            if (volumeTarget.Volume != null)
                            {
                                for (int i = 0; i < volumeTypes.Count; i++)
                                {
                                    selected = i;
                                    if (volumeTarget.Volume.GetType() == volumeTypes[i])
                                        break;
                                }
                            }
                            selected = EditorGUILayout.Popup("Volume Type", selected, volumeTypes.Select(v => v.Name + " (" + v.Namespace + ")").ToArray());

                            // set the brush volume type:
                            for (int i = 0; i < volumeBrushes.Length; i++)
                            {
                                BrushBase target = volumeBrushes[i];

                                // if the brush does not have a volume yet or the wrong one, create the selected type now:
                                if (target.Volume == null || target.Volume.GetType() != volumeTypes[selected])
                                {
                                    target.Volume = (Volume)ScriptableObject.CreateInstance(volumeTypes[selected]);
                                    if (serializedObject.targetObject != null)
                                    {
                                        serializedObject.ApplyModifiedProperties();
                                        System.Array.ForEach(volumeBrushes, item => item.Invalidate(true));
                                    }
                                }
                            }

                            // custom volume inspector:
                            if (volumeTarget.Volume.OnInspectorGUI(volumeBrushes.Select(b => b.Volume).ToArray()))
                            {
                                if (serializedObject.targetObject != null)
                                {
                                    serializedObject.ApplyModifiedProperties();
                                    System.Array.ForEach(volumeBrushes, item => item.Invalidate(true));
                                }
                            }
                        }
                    }
                }
            }

            // custom inspector:
            DoInspectorGUI();

            using (NamedVerticalScope scope = new NamedVerticalScope("Modifiers"))
            {
                // scrollVector = EditorGUILayout.BeginScrollView(scrollVector, GUILayout.MaxHeight(500));
                modifierListReorderable.DoLayoutList();
                if (BrushTarget.modifiers != null) {
                    bool anyChanges = false;
                    foreach (BrushModifier modifier in BrushTarget.modifiers)
                        if (modifier.changed)
                            anyChanges = true;
                    if (anyChanges)
                        foreach (BrushCache cache in BrushTarget.caches)
                            cache.shouldBuildVisual = true;
                }
                // EditorGUILayout.EndScrollView();
            }
        }
	}
}
