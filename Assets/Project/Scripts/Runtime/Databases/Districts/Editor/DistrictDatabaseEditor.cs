using UnityEditor;

namespace SBabchuk.Runtime.Databases.Districts
{
    [CustomEditor(typeof(DistrictDatabase))]
    public sealed class DistrictDatabaseEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var problems = DistrictValidator.ValidateDatabase((DistrictDatabase)target);
            if (problems.Count == 0)
                return;

            EditorGUILayout.Space();
            foreach (var problem in problems)
                EditorGUILayout.HelpBox(problem, MessageType.Warning);
        }
    }
}
