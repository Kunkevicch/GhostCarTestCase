using System;
using UnityEngine;

[Serializable]
public class GhostDataListItem : ISerializationCallbackReceiver
{
    [NonSerialized]
    public Vector3 position = Vector3.zero;

    [NonSerialized]
    public Quaternion rotation = Quaternion.identity;

    [NonSerialized]
    public float timeBeforePlayerFinished = 0;

    [SerializeField]
    private int t = 0;

    [SerializeField]
    private int pX = 0;

    [SerializeField]
    private int pY = 0;

    [SerializeField]
    private int pZ = 0;

    [SerializeField]
    private int rX = 0;

    [SerializeField]
    private int rY = 0;

    [SerializeField]
    private int rZ = 0;

    [SerializeField]
    private int rW = 1;

    public GhostDataListItem(Vector3 savedPosition, Quaternion savedRotation, float time)
    {
        position = savedPosition;
        rotation = savedRotation;
        timeBeforePlayerFinished = time;
    }

    public void OnBeforeSerialize()
    {
        t = (int)(timeBeforePlayerFinished * 1000.0f);
        pX = (int)(position.x * 1000f);
        pY = (int)(position.y * 1000f);
        pZ = Mathf.RoundToInt(position.z);
        rX = Mathf.RoundToInt(rotation.x);
        rY = Mathf.RoundToInt(rotation.y);
        rZ = Mathf.RoundToInt(rotation.z);
        rW = Mathf.RoundToInt(rotation.w);
    }

    public void OnAfterDeserialize()
    {
        t = (int)(timeBeforePlayerFinished / 1000.0f);

        position.x = pX / 1000;
        position.y = pY / 1000;
        position.z = pZ / 1000;

        rotation.x = rX / 1000;
        rotation.y = rY / 1000;
        rotation.z = rZ / 1000;
        rotation = new Quaternion(Mathf.RoundToInt(rX), Mathf.RoundToInt(rY), Mathf.RoundToInt(rZ), Mathf.RoundToInt(rW));
    }
}
