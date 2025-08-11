using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GhostData
{
    [SerializeField] private List<GhostDataListItem> recordList = new();

    public void AddDataItem(GhostDataListItem item)
    => recordList.Add(item);

    public List<GhostDataListItem> GetData() 
    => recordList;
}
