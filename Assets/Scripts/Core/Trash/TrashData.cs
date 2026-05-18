using UnityEngine;

[CreateAssetMenu(fileName = "NewTrashData", menuName = "Game/Trash Data")]
public class TrashData : ScriptableObject
{
    public string trashName;
    public Sprite sprite;
    public float weight = 1f;
    public int scoreValue = 100;
}