using System.Collections.Generic;
using UnityEngine;

public class RoomTransient : MonoBehaviour
{
    private static readonly HashSet<RoomTransient> activeObjects = new HashSet<RoomTransient>();

    private void OnEnable()
    {
        activeObjects.Add(this);
    }

    private void OnDisable()
    {
        activeObjects.Remove(this);
    }

    public static void ClearAll()
    {
        List<RoomTransient> objectsToDestroy = new List<RoomTransient>(activeObjects);

        foreach (RoomTransient roomObject in objectsToDestroy)
        {
            if (roomObject == null)
                continue;

            roomObject.gameObject.SetActive(false);

            Destroy(roomObject.gameObject);
        }
    }
}