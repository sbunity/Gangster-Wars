using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SBabchuk.Runtime.Databases
{
    [CustomPropertyDrawer(typeof(ResourceReference), true)]
    public sealed class ResourceReferenceDrawer : PropertyDrawer
    {
        private const string GuidField = "_guid";
        private const string PathField = "_path";
        private const string ResourcesFolder = "/Resources/";
        private const int ProblemLines = 2;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var height = EditorGUIUtility.singleLineHeight;
            if (GetProblem(property, LoadAsset(property)) != null)
                height += EditorGUIUtility.standardVerticalSpacing + EditorGUIUtility.singleLineHeight * ProblemLines;

            return height;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var guid = property.FindPropertyRelative(GuidField);
            var path = property.FindPropertyRelative(PathField);
            var asset = LoadAsset(property);
            SyncPath(path, asset);

            EditorGUI.BeginProperty(position, label, property);

            var fieldRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            EditorGUI.BeginChangeCheck();
            var selected = EditorGUI.ObjectField(fieldRect, label, asset, GetAssetType(), false);
            if (EditorGUI.EndChangeCheck())
            {
                Assign(guid, path, selected);
                asset = selected;
            }

            var problem = GetProblem(property, asset);
            if (problem != null)
            {
                var problemRect = new Rect(
                    position.x,
                    fieldRect.yMax + EditorGUIUtility.standardVerticalSpacing,
                    position.width,
                    EditorGUIUtility.singleLineHeight * ProblemLines);
                EditorGUI.HelpBox(EditorGUI.IndentedRect(problemRect), problem, MessageType.Error);
            }

            EditorGUI.EndProperty();
        }

        public static string ToResourcesPath(string assetPath)
        {
            var index = assetPath.LastIndexOf(ResourcesFolder, StringComparison.Ordinal);
            if (index < 0)
                return string.Empty;

            var relativePath = assetPath.Substring(index + ResourcesFolder.Length);
            var extensionIndex = relativePath.LastIndexOf('.');
            return extensionIndex > 0 ? relativePath.Substring(0, extensionIndex) : relativePath;
        }

        private Object LoadAsset(SerializedProperty property)
        {
            var assetPath = AssetDatabase.GUIDToAssetPath(property.FindPropertyRelative(GuidField).stringValue);
            if (string.IsNullOrEmpty(assetPath))
                return null;

            var assetType = GetAssetType();
            if (!typeof(Component).IsAssignableFrom(assetType))
                return AssetDatabase.LoadAssetAtPath(assetPath, assetType);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            return prefab != null ? prefab.GetComponent(assetType) : null;
        }

        private static void SyncPath(SerializedProperty path, Object asset)
        {
            if (asset == null)
                return;

            var resourcesPath = ToResourcesPath(AssetDatabase.GetAssetPath(asset));
            if (path.stringValue != resourcesPath)
                path.stringValue = resourcesPath;
        }

        private static void Assign(SerializedProperty guid, SerializedProperty path, Object asset)
        {
            var assetPath = asset != null ? AssetDatabase.GetAssetPath(asset) : string.Empty;
            guid.stringValue = asset != null ? AssetDatabase.AssetPathToGUID(assetPath) : string.Empty;
            path.stringValue = asset != null ? ToResourcesPath(assetPath) : string.Empty;
        }

        private static string GetProblem(SerializedProperty property, Object asset)
        {
            var guid = property.FindPropertyRelative(GuidField).stringValue;
            if (string.IsNullOrEmpty(guid))
                return null;

            if (asset == null)
                return "The referenced asset is missing.";

            return string.IsNullOrEmpty(property.FindPropertyRelative(PathField).stringValue)
                ? $"{asset.name} must be inside a Resources folder to load at runtime."
                : null;
        }

        private Type GetAssetType()
        {
            var type = fieldInfo.FieldType;
            if (type.IsArray)
                type = type.GetElementType();
            else if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
                type = type.GetGenericArguments()[0];

            while (type != null && !(type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ResourceReference<>)))
                type = type.BaseType;

            return type != null ? type.GetGenericArguments()[0] : typeof(Object);
        }
    }
}
