using UnityEngine;

[CreateAssetMenu(fileName = "GoldRewardData", menuName = "Death's Last Draw/Rewards/Gold Rewards")]
public class GoldRewardData : ScriptableObject
{
    [Header("Room Clear Rewards")]
    [SerializeField, Min(0)] private int startingRoomGold = 50;
    [SerializeField, Min(0)] private int normalRoomGold = 100;
    [SerializeField, Min(0)] private int bossRoomGold = 250;

    [Header("Hitless Bonuses")]
    [SerializeField, Min(0)] private int roomHitlessBonus = 50;
    [SerializeField, Min(0)] private int bossHitlessBonus = 100;

    public int GetBaseReward(RunRoomType roomType)
    {
        switch (roomType)
        {
            case RunRoomType.Starting:
                return startingRoomGold;

            case RunRoomType.Normal:
                return normalRoomGold;

            case RunRoomType.Boss:
                return bossRoomGold;

            default:
                return 0;
        }
    }

    public int GetHitlessBonus(RunRoomType roomType)
    {
        switch (roomType)
        {
            case RunRoomType.Starting:
            case RunRoomType.Normal:
                return roomHitlessBonus;

            case RunRoomType.Boss:
                return bossHitlessBonus;

            default:
                return 0;
        }
    }

    public int GetTotalReward(RunRoomType roomType, bool hitless)
    {
        return GetBaseReward(roomType) + (hitless ? GetHitlessBonus(roomType) : 0);
    }
}