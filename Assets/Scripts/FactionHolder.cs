using UnityEngine;

public class FactionHolder : MonoBehaviour
{
    [SerializeField] private Faction _faction;

    public Faction Faction => _faction;
}
