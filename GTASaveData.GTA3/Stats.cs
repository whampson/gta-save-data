using System;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class Stats : SaveDataObject
    {
        public const int NumPedTypes = 23;
        public const int NumFastestTimes = 16;
        public const int NumHighestScores = 16;
        public const int MaxMissionPassedNameLength = 8;

        private int m_peopleKilledByPlayer;
        private int m_peopleKilledByOthers;
        private int m_carsExploded;
        private int m_roundsFiredByPlayer;
        private ObservableArray<int> m_pedsKilledOfThisType;
        private int m_helisDestroyed;
        private int m_progressMade;
        private int m_totalProgressInGame;
        private int m_kgsOfExplosivesUsed;
        private int m_instantHitsFiredByPlayer;
        private int m_instantHitsHitByPlayer;
        private int m_carsCrushed;
        private int m_headsPopped;
        private int m_timesArrested;
        private int m_timesDied;
        private int m_daysPassed;
        private int m_mmRain;
        private float m_maximumJumpDistance;
        private float m_maximumJumpHeight;
        private int m_maximumJumpFlips;
        private int m_maximumJumpSpins;
        private int m_bestStuntJump;
        private int m_numberOfUniqueJumpsFound;
        private int m_totalNumberOfUniqueJumps;
        private int m_missionsGiven;
        private int m_missionsPassed;
        private int m_passengersDroppedOffWithTaxi;
        private int m_moneyMadeWithTaxi;
        private bool m_industrialPassed;
        private bool m_commercialPassed;
        private bool m_suburbanPassed;
        private int m_elBurroTime;
        private float m_distanceTravelledOnFoot;
        private float m_distanceTravelledInVehicle;
        private int m_record4x4One;
        private int m_record4x4Two;
        private int m_record4x4Three;
        private int m_record4x4Mayhem;
        private int m_livesSavedWithAmbulance;
        private int m_criminalsCaught;
        private int m_highestLevelAmbulanceMission;
        private int m_firesExtinguished;
        private int m_longestFlightInDodo;
        private int m_timeTakenDefuseMission;
        private int m_numberKillFrenziesPassed;
        private int m_totalNumberKillFrenzies;
        private int m_totalNumberMissions;
        private ObservableArray<int> m_fastestTimes;
        private ObservableArray<int> m_highestScores;
        private int m_killsSinceLastCheckpoint;
        private int m_totalLegitimateKills;
        private string m_lastMissionPassedName;

        public Stats()
        {
            m_pedsKilledOfThisType = ArrayHelper.CreateArray<int>(NumPedTypes);
            m_fastestTimes = ArrayHelper.CreateArray<int>(NumFastestTimes);
            m_highestScores = ArrayHelper.CreateArray<int>(NumHighestScores);
            m_lastMissionPassedName = "";
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_peopleKilledByPlayer = buf.ReadInt32();
            m_peopleKilledByOthers = buf.ReadInt32();
            m_carsExploded = buf.ReadInt32();
            m_roundsFiredByPlayer = buf.ReadInt32();
            m_pedsKilledOfThisType = buf.ReadArray<int>(NumPedTypes);
            m_helisDestroyed = buf.ReadInt32();
            m_progressMade = buf.ReadInt32();
            m_totalProgressInGame = buf.ReadInt32();
            m_kgsOfExplosivesUsed = buf.ReadInt32();
            m_instantHitsFiredByPlayer = buf.ReadInt32();
            m_instantHitsHitByPlayer = buf.ReadInt32();
            m_carsCrushed = buf.ReadInt32();
            m_headsPopped = buf.ReadInt32();
            m_timesArrested = buf.ReadInt32();
            m_timesDied = buf.ReadInt32();
            m_daysPassed = buf.ReadInt32();
            m_mmRain = buf.ReadInt32();
            m_maximumJumpDistance = buf.ReadFloat();
            m_maximumJumpHeight = buf.ReadFloat();
            m_maximumJumpFlips = buf.ReadInt32();
            m_maximumJumpSpins = buf.ReadInt32();
            m_bestStuntJump = buf.ReadInt32();
            m_numberOfUniqueJumpsFound = buf.ReadInt32();
            m_totalNumberOfUniqueJumps = buf.ReadInt32();
            m_missionsGiven = buf.ReadInt32();
            m_missionsPassed = buf.ReadInt32();
            m_passengersDroppedOffWithTaxi = buf.ReadInt32();
            m_moneyMadeWithTaxi = buf.ReadInt32();
            m_industrialPassed = buf.ReadBool(4);
            m_commercialPassed = buf.ReadBool(4);
            m_suburbanPassed = buf.ReadBool(4);
            m_elBurroTime = buf.ReadInt32();
            m_distanceTravelledOnFoot = buf.ReadFloat();
            m_distanceTravelledInVehicle = buf.ReadFloat();
            m_record4x4One = buf.ReadInt32();
            m_record4x4Two = buf.ReadInt32();
            m_record4x4Three = buf.ReadInt32();
            m_record4x4Mayhem = buf.ReadInt32();
            m_livesSavedWithAmbulance = buf.ReadInt32();
            m_criminalsCaught = buf.ReadInt32();
            m_highestLevelAmbulanceMission = buf.ReadInt32();
            m_firesExtinguished = buf.ReadInt32();
            m_longestFlightInDodo = buf.ReadInt32();
            m_timeTakenDefuseMission = buf.ReadInt32();
            m_numberKillFrenziesPassed = buf.ReadInt32();
            m_totalNumberKillFrenzies = buf.ReadInt32();
            m_totalNumberMissions = buf.ReadInt32();
            m_fastestTimes = buf.ReadArray<int>(NumFastestTimes);
            m_highestScores = buf.ReadArray<int>(NumHighestScores);
            m_killsSinceLastCheckpoint = buf.ReadInt32();
            m_totalLegitimateKills = buf.ReadInt32();
            m_lastMissionPassedName = buf.ReadChars(MaxMissionPassedNameLength);

            Debug.Assert(buf.Offset == SizeOf<Stats>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_peopleKilledByPlayer);
            buf.Write(m_peopleKilledByOthers);
            buf.Write(m_carsExploded);
            buf.Write(m_roundsFiredByPlayer);
            buf.Write(m_pedsKilledOfThisType, NumPedTypes);
            buf.Write(m_helisDestroyed);
            buf.Write(m_progressMade);
            buf.Write(m_totalProgressInGame);
            buf.Write(m_kgsOfExplosivesUsed);
            buf.Write(m_instantHitsFiredByPlayer);
            buf.Write(m_instantHitsHitByPlayer);
            buf.Write(m_carsCrushed);
            buf.Write(m_headsPopped);
            buf.Write(m_timesArrested);
            buf.Write(m_timesDied);
            buf.Write(m_daysPassed);
            buf.Write(m_mmRain);
            buf.Write(m_maximumJumpDistance);
            buf.Write(m_maximumJumpHeight);
            buf.Write(m_maximumJumpFlips);
            buf.Write(m_maximumJumpSpins);
            buf.Write(m_bestStuntJump);
            buf.Write(m_numberOfUniqueJumpsFound);
            buf.Write(m_totalNumberOfUniqueJumps);
            buf.Write(m_missionsGiven);
            buf.Write(m_missionsPassed);
            buf.Write(m_passengersDroppedOffWithTaxi);
            buf.Write(m_moneyMadeWithTaxi);
            buf.Write(m_industrialPassed, 4);
            buf.Write(m_commercialPassed, 4);
            buf.Write(m_suburbanPassed, 4);
            buf.Write(m_elBurroTime);
            buf.Write(m_distanceTravelledOnFoot);
            buf.Write(m_distanceTravelledInVehicle);
            buf.Write(m_record4x4One);
            buf.Write(m_record4x4Two);
            buf.Write(m_record4x4Three);
            buf.Write(m_record4x4Mayhem);
            buf.Write(m_livesSavedWithAmbulance);
            buf.Write(m_criminalsCaught);
            buf.Write(m_highestLevelAmbulanceMission);
            buf.Write(m_firesExtinguished);
            buf.Write(m_longestFlightInDodo);
            buf.Write(m_timeTakenDefuseMission);
            buf.Write(m_numberKillFrenziesPassed);
            buf.Write(m_totalNumberKillFrenzies);
            buf.Write(m_totalNumberMissions);
            buf.Write(m_fastestTimes, NumFastestTimes);
            buf.Write(m_highestScores, NumHighestScores);
            buf.Write(m_killsSinceLastCheckpoint);
            buf.Write(m_totalLegitimateKills);
            buf.Write(m_lastMissionPassedName, MaxMissionPassedNameLength);

            Debug.Assert(buf.Offset == SizeOf<Stats>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 420;
        }
    }
}
