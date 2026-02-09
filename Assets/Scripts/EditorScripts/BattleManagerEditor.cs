using UnityEngine;
using System.Collections;
using UnityEditor;

[CustomEditor(typeof(BattleManager))]
public class BattleManagerEditor : Editor
{
    BattleManager _battleManager;
    SerializedObject _sObject;

    private void OnEnable()
    {
        _battleManager = target as BattleManager;
        _sObject = new SerializedObject(_battleManager);
    }

    public override void OnInspectorGUI()
    {
        _sObject.Update();

        DrawCustomInspector();

        if (GUI.changed)
        {
            EditorUtility.SetDirty(_battleManager);
            _sObject.ApplyModifiedProperties();
        }
    }

    private void DrawCustomInspector()
    {
        DrawHead();

        DrawSettings();

        DrawView();

        DrawOther();
    }

    private void DrawHead()
    {
        EditorGUILayout.LabelField("Battle Manager", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = 16 });
        EditorGUILayout.Space();
    }

    private void DrawSettings()
    {
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Основные настройки", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = 12 });
        EditorGUILayout.Space();

        _battleManager.testModificators = (ModificatorsData_SO)EditorGUILayout.ObjectField(
            new GUIContent("Modificators data", "Select modificators data for building Units"),
            _battleManager.testModificators,
            typeof(ModificatorsData_SO),
            false);

        _battleManager.poolManager = (PoolManager) EditorGUILayout.ObjectField(
            new GUIContent("Pool Manager", "Select pool manager"),
            _battleManager.poolManager,
            typeof(PoolManager),
            true);

        _battleManager.army1_parentTransform = (Transform)EditorGUILayout.ObjectField(
            new GUIContent("First Army Parent Transform", "Parent transform that affects the grouping and positioning of units."),
            _battleManager.army1_parentTransform, 
            typeof(Transform), 
            true);

        _battleManager.army2_parentTransform = (Transform)EditorGUILayout.ObjectField(
            new GUIContent("Second Army Parent Transform", "Parent transform that affects the grouping and positioning of units."),
            _battleManager.army2_parentTransform,
            typeof(Transform),
            true);

        _battleManager.unitsAmount = (byte)EditorGUILayout.Slider(
            new GUIContent("Units Amount"),
            _battleManager.unitsAmount,
            0,
            255);

        _battleManager.unitPositionStep = EditorGUILayout.Slider(
            new GUIContent("Unit Position Step",
            "The step at which units are positioned one after another"),
            _battleManager.unitPositionStep, 
            0, 
            3);
    }

    private void DrawView()
    {
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Настройки отображения", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = 12 });
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("UI управление", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = 10 });
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("UI (Стартовый)", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 10 });
        EditorGUILayout.Space();

        _battleManager.startControls = (GameObject)EditorGUILayout.ObjectField(
            new GUIContent("Start Controls Group"),
            _battleManager.startControls, 
            typeof(GameObject), 
            true);

        _battleManager.randomArmy = (CustomButton)EditorGUILayout.ObjectField(
            new GUIContent("Random Button"),
            _battleManager.randomArmy,
            typeof(CustomButton),
            false);

        _battleManager.startSimulation = (CustomButton)EditorGUILayout.ObjectField(
            new GUIContent("Simulation Button"),
            _battleManager.startSimulation,
            typeof(CustomButton),
            false);

        EditorGUILayout.LabelField("UI (конечный)", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 10 });
        EditorGUILayout.Space();

        _battleManager.endControls = (GameObject)EditorGUILayout.ObjectField(
            new GUIContent("End Controls Group"),
            _battleManager.endControls,
            typeof(GameObject),
            true);

        _battleManager.restartButton = (CustomButton)EditorGUILayout.ObjectField(
            new GUIContent("Restart Button"),
            _battleManager.restartButton,
            typeof(CustomButton),
            false);

        EditorGUILayout.LabelField("UI (состояние)", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = 10 });
        EditorGUILayout.Space();

        _battleManager._firstArmyCount = (UnitsCount)EditorGUILayout.ObjectField(
            new GUIContent("First Army Count Text"),
            _battleManager._firstArmyCount,
            typeof(UnitsCount),
            true);

        _battleManager._secondArmyCount = (UnitsCount)EditorGUILayout.ObjectField(
            new GUIContent("Second Army Count Text"),
            _battleManager._secondArmyCount,
            typeof(UnitsCount),
            true);
    }

    private void DrawOther()
    {
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Прочие настройки", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = 12 });
        EditorGUILayout.Space();

        _battleManager.PerunAttackAmount = EditorGUILayout.IntField(
            new GUIContent("Perun Attack Strength", "Perun Attack Strength. (When there is only one unit left on the field, Perun comes to its aid, attacking enemies)"),
            _battleManager.PerunAttackAmount);
    }
}
