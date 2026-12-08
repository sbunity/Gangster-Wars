using System;
using System.Linq;
using SBabchuk.Runtime.Databases.Districts.Conditions;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace SBabchuk.Runtime.Databases.Districts
{
    [CustomEditor(typeof(DistrictConfig))]
    public sealed class DistrictConfigEditor : Editor
    {
        private const string ConditionSuffix = "Condition";
        private const float ElementPadding = 2f;
        private const float FoldoutIndent = 12f;

        private SerializedProperty _id;
        private SerializedProperty _chapters;
        private SerializedProperty _chapterScrollView;
        private SerializedProperty _unlockMode;
        private SerializedProperty _unlockedArt;
        private SerializedProperty _lockedArt;
        private ReorderableList _completionConditions;

        private void OnEnable()
        {
            _id = serializedObject.FindProperty("_id");
            _chapters = serializedObject.FindProperty("_chapters");
            _chapterScrollView = serializedObject.FindProperty("_chapterScrollView");
            _unlockMode = serializedObject.FindProperty("_unlockMode");
            _unlockedArt = serializedObject.FindProperty("_unlockedArt");
            _lockedArt = serializedObject.FindProperty("_lockedArt");

            _completionConditions = new ReorderableList(serializedObject, serializedObject.FindProperty("_completionConditions"), true, true, true, true)
            {
                drawHeaderCallback = rect => EditorGUI.LabelField(rect, "Completion Conditions (all must be met)"),
                drawElementCallback = DrawCondition,
                elementHeightCallback = GetConditionHeight,
                onAddDropdownCallback = ShowAddConditionMenu,
            };
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(_id);
            EditorGUILayout.PropertyField(_chapters);
            EditorGUILayout.PropertyField(_chapterScrollView);

            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(_unlockMode);
            var unlockMode = (DistrictUnlockMode)_unlockMode.intValue;
            if (unlockMode != DistrictUnlockMode.AlwaysLocked)
                EditorGUILayout.PropertyField(_unlockedArt, true);
            if (unlockMode != DistrictUnlockMode.AlwaysUnlocked)
                EditorGUILayout.PropertyField(_lockedArt, true);

            EditorGUILayout.Space();
            _completionConditions.DoLayoutList();

            serializedObject.ApplyModifiedProperties();

            foreach (var problem in DistrictValidator.ValidateDistrict((DistrictConfig)target))
                EditorGUILayout.HelpBox(problem, MessageType.Warning);
        }

        private void DrawCondition(Rect rect, int index, bool isActive, bool isFocused)
        {
            var element = _completionConditions.serializedProperty.GetArrayElementAtIndex(index);
            var label = new GUIContent(GetConditionName(element.managedReferenceValue?.GetType()));
            rect.y += ElementPadding;

            if (!element.hasVisibleChildren)
            {
                EditorGUI.LabelField(new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight), label);
                return;
            }

            rect.x += FoldoutIndent;
            rect.width -= FoldoutIndent;
            rect.height = EditorGUI.GetPropertyHeight(element, label, true);
            EditorGUI.PropertyField(rect, element, label, true);
        }

        private float GetConditionHeight(int index)
        {
            var element = _completionConditions.serializedProperty.GetArrayElementAtIndex(index);
            var height = element.hasVisibleChildren
                ? EditorGUI.GetPropertyHeight(element, true)
                : EditorGUIUtility.singleLineHeight;
            return height + ElementPadding * 2f;
        }

        private void ShowAddConditionMenu(Rect buttonRect, ReorderableList list)
        {
            var menu = new GenericMenu();
            var conditionTypes = TypeCache.GetTypesDerivedFrom<DistrictCompletionCondition>()
                .Where(type => !type.IsAbstract && !type.IsGenericTypeDefinition && type.IsSerializable)
                .OrderBy(type => type.Name);

            foreach (var type in conditionTypes)
                menu.AddItem(new GUIContent(GetConditionName(type)), false, () => AddCondition(type));

            if (menu.GetItemCount() == 0)
                menu.AddDisabledItem(new GUIContent("No condition types found"));

            menu.DropDown(buttonRect);
        }

        private void AddCondition(Type type)
        {
            serializedObject.Update();
            var conditions = _completionConditions.serializedProperty;
            conditions.arraySize++;
            conditions.GetArrayElementAtIndex(conditions.arraySize - 1).managedReferenceValue = Activator.CreateInstance(type);
            serializedObject.ApplyModifiedProperties();
        }

        private static string GetConditionName(Type type)
        {
            if (type == null)
                return "Empty (no condition type)";

            var name = type.Name.EndsWith(ConditionSuffix, StringComparison.Ordinal)
                ? type.Name.Substring(0, type.Name.Length - ConditionSuffix.Length)
                : type.Name;
            return ObjectNames.NicifyVariableName(name);
        }
    }
}
