using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LocationData", menuName = "Location/LocationData", order = 0)]

public class LocationData : ScriptableObject
{
    public enum Pos : int
    {
        Left,
        Middle,
        Right,
    }
    public enum TypePrefab: int
    {
        ObstaclePrefabs,
        FullMadePrefabs
    }

    private readonly float LEFT_LINE = -3.0f;
    private readonly float MIDDLE_LINE = 0.0f;
    private readonly float RIGHT_LINE = 3.0f;

    public GameObject coinPrefab;
    public GameObject[] obstaclePrefabs;
    public GameObject[] fullMadePrefabs;

    private float _distanceY;
    public (GameObject[], TypePrefab) GetRandomPrefabArray()
    {
        List<GameObject[]> listPrefabArray = new List<GameObject[]>() { obstaclePrefabs, fullMadePrefabs};
        var index = UnityEngine.Random.Range(0, Enum.GetNames(typeof(TypePrefab)).Length);
        return (listPrefabArray[index], (TypePrefab) index);
    }
    public (Vector3, Vector3) InitializeObstacle(TypePrefab type)
    {
        switch (type)
        {
            case TypePrefab.ObstaclePrefabs:
                return SetPosObstacle();
            case TypePrefab.FullMadePrefabs:
                return (new Vector3(0, 0, 0), new Vector3(0,0,0));
        }
        return (new Vector3(0, 0, 0), new Vector3(0, 0, 0));
    }

    public (Vector3, Vector3) SetPosObstacle()
    {
        Pos posObstacle = GetRandomPos();
        switch (posObstacle)
        {
            case Pos.Left:
                return (new Vector3(LEFT_LINE, 0, 0), new Vector3(GetRandomCoinPos(Pos.Left), 0, 0));
            case Pos.Right:
                return (new Vector3(RIGHT_LINE, 0, 0), new Vector3(GetRandomCoinPos(Pos.Right), 0, 0));
            case Pos.Middle:
                return (new Vector3(MIDDLE_LINE, 0, 0), new Vector3(GetRandomCoinPos(Pos.Middle), 0, 0));
        }
        return (new Vector3(0, 0, 0), new Vector3(0, 0, 0));
    }
    public TypePrefab GetObstaclePrefabType()
    {
        return TypePrefab.ObstaclePrefabs;
    }
    public Vector3 SetPos()
    {
        Pos pos = GetRandomPos();
        switch (pos)
        {
            case Pos.Left:
                return new Vector3(LEFT_LINE, 0, 0);
            case Pos.Right:
                return new Vector3(RIGHT_LINE, 0, 0);
            case Pos.Middle:
                return new Vector3(MIDDLE_LINE, 0, 0);
        }
        return new Vector3(0, 0, 0);
    }
    private Pos GetRandomPos()
    {
        var pos = UnityEngine.Random.Range(0, Enum.GetNames(typeof(Pos)).Length);
        return (Pos)pos;
    }

    private bool CheckPos(Pos pos)
    {
        bool 
        return
    }
    private float GetRandomCoinPos(Pos posObstacle)
    {
        var pos = 0;
        while (posObstacle == (Pos)pos)
        {
            pos = UnityEngine.Random.Range(0, Enum.GetNames(typeof(Pos)).Length);
        }
        return pos;
    }
}
