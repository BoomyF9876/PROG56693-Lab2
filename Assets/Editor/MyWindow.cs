using UnityEngine;
using UnityEditor;
using NUnit.Framework;
using System.Collections.Generic;

public class MyWindow: EditorWindow
{
    //PlayerPrefs
    string name;
    string team;
    int jerseynum;
    bool healthy;

    public enum POSITIONS
    {
        CENTRE = 0,
        LEFTWING = 1,
        RIGHTWING = 2,
        DEFENCE = 3,
        GOALIE = 4
    }

    POSITIONS pos;
    bool active;

    float speed;
    float strength;
    float agility;

    int yearsInLeague;
    int goals;
    int assists;

    public enum SHAPES
    {
        CUBE = 0,
        PLANE = 1,
        SPHERE = 2,
        CAPSULE = 3,
        QUAD = 4,
        PARTICLE = 5
    }

    SHAPES newshape;
    List<SHAPES> s = new List<SHAPES>();

    [MenuItem("PROG56693/My Window")]
    public static void ShowWindow()
    {
        EditorWindow.GetWindow(typeof(MyWindow));
    }

    private void OnGUI()
    {
        GUILayout.Label("Hockey player editor", EditorStyles.boldLabel);

        name = EditorGUILayout.TextField("Players Full Name", name);
        team = EditorGUILayout.TextField("Team", team);
        pos = (POSITIONS)EditorGUILayout.EnumPopup("Position", pos);
        jerseynum = EditorGUILayout.IntSlider("Jersey Num", jerseynum, 1, 99);

        active = EditorGUILayout.BeginToggleGroup("Not Retired?", active);
        healthy = EditorGUILayout.Toggle("Healthy: ", healthy);
        speed = EditorGUILayout.Slider("Speed: ", speed, 0, 100);
        strength = EditorGUILayout.Slider("Strength: ", strength, 0, 100);
        agility = EditorGUILayout.Slider("Agility: ", agility, 0, 100);
        yearsInLeague = EditorGUILayout.IntSlider("years: ", yearsInLeague, 0, 20);
        goals = EditorGUILayout.IntSlider("Goals: ", goals, 0, 500);
        assists = EditorGUILayout.IntSlider("Assists: ", assists, 0, 500);
        EditorGUILayout.EndToggleGroup();

        if (GUILayout.Button("Save Entry"))
        {
            Debug.Log("Saving Data ...");
        }

        GUILayout.Label("Name: " + name);
        GUILayout.Label("Team: " + team);
        GUILayout.Label("Jersey: " + jerseynum);
        GUILayout.Label("Position: " + pos);

        if (active)
        {
            GUILayout.Label("Status: Active");
            GUILayout.Label("Speed: " + speed);
            GUILayout.Label("Strength: " + strength);
            GUILayout.Label("Agility: " + agility);
            GUILayout.Label("Years: " + yearsInLeague);
            GUILayout.Label("Goals: " + goals);
            GUILayout.Label("Assists: " + assists);
        }
        else
        {
            GUILayout.Label("Status: Retired");
        }

        newshape = (SHAPES)EditorGUILayout.EnumPopup("Choose shape to add", newshape);
        
        if (GUILayout.Button("Add New Object"))
        {
            Debug.Log("Inserting...");

            GameObject g;

            if (newshape == SHAPES.PLANE)
            {
                g = GameObject.CreatePrimitive(PrimitiveType.Plane);
            }
            else if (newshape == SHAPES.CUBE)
            {
                g = GameObject.CreatePrimitive(PrimitiveType.Cube);
                g.transform.position = new Vector3(0, 0.5f, 0);
            }
            else if (newshape == SHAPES.SPHERE)
            {
                g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                g.transform.position = new Vector3(0, 0.5f, 0);
            }
            else if (newshape == SHAPES.QUAD)
            {
                g = GameObject.CreatePrimitive(PrimitiveType.Quad);
                g.transform.position = new Vector3(2, 1, 0);
            }
            else
            {
                g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                g.transform.position = new Vector3(-2, 1, 0);
            }

            GameObjectUtility.SetParentAndAlign(g, Selection.activeObject as GameObject);
            Undo.RegisterCreatedObjectUndo(g, "Create " + g.name);
            Selection.activeObject = g;
        }
    
    }
}
