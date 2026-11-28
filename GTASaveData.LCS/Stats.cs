using GTASaveData.Interfaces;
using System;
using System.Diagnostics;
using System.Linq;

namespace GTASaveData.LCS
{
    [SaveData]
    public partial class Stats : SaveDataObject
    {
        public const int NumPedTypes = 23;
        public const int NumProperties = 15;
        public const int NumFastestTimes = 23;
        public const int NumHighestScores = 5;
        public const int NumBanditRaces = 3;
        public const int NumStreetRaces = 6;
        public const int NumDirtBikeRaces = 10;
        public const int NumRadioStations = 10;
        public const int NumRadioStationsMobile = 11;
        public const int LastMissionPassedNameLength = 8;

        private int m_peopleKilledByPlayer;
        private int m_peopleKilledByOthers;
        private int m_carsExploded;
        private int m_boatsExploded;
        private int m_tyresPopped;
        private int m_roundsFiredByPlayer;
        private ObservableArray<int> m_pedsKilledOfThisType;
        private int m_helisDestroyed;
        private float m_progressMade;
        private float m_totalProgressInGame;
        private int m_kgsOfExplosivesUsed;
        private int m_bulletsThatHit;
        private int m_carsCrushed;
        private int m_headsPopped;
        private int m_wantedStarsAttained;
        private int m_wantedStarsEvaded;
        private int m_timesArrested;
        private int m_timesDied;
        private int m_daysPassed;
        private int m_safeHouseVisits;
        private int m_sprayings;
        private float m_maximumJumpDistance;
        private float m_maximumJumpHeight;
        private int m_maximumJumpFlips;
        private int m_maximumJumpSpins;
        private int m_bestStuntJump;
        private int m_numberOfUniqueJumpsFound;
        private int m_totalNumberOfUniqueJumps;
        private int m_missionsGiven;
        private int m_passengersDroppedOffWithTaxi;
        private int m_moneyMadeWithTaxi;
        private bool m_industrialPassed;
        private bool m_commercialPassed;
        private bool m_suburbanPassed;
        private bool m_pamphletMissionPassed; // vc leftover
        private bool m_noMoreHurricanes; // vc leftover; no effect?
        private float m_distanceTravelledOnFoot;
        private float m_distanceTravelledByCar;
        private float m_distanceTravelledByBike;
        private float m_distanceTravelledByBoat;
        private float m_distanceTravelledByPlane; // vc leftover
        private int m_livesSavedWithAmbulance;
        private int m_criminalsCaught;
        private int m_firesExtinguished;
        private int m_highestLevelVigilanteMission;
        private int m_highestLevelAmbulanceMission;
        private int m_highestLevelFireMission;
        private int m_photosTaken;
        private int m_numberKillFrenziesPassed;
        private int m_maxSecondsOnCarnageLeft;
        private int m_maxKillsOnRcTriad;
        private int m_totalNumberKillFrenzies;
        private int m_totalNumberMissions;
        private int m_timesDrowned;
        private int m_seagullsKilled;
        private float m_weaponBudget;
        private int m_loanSharks; // vc leftover
        private int m_movieStunts; // vc leftover
        private float m_pizzasDelivered;
        private float m_noodlesDelivered;
        private float m_moneyMadeFromTourist;
        private float m_touristsTakenToSpots;
        private int m_garbagePickups; // vc leftover; no relation to Trash Dash
        private int m_iceCreamSold; // vc leftover?
        private int m_topShootingRangeScore; // vc leftover
        private int m_shootingRank; // vc leftover
        private float m_topScrapyardChallengeScore;
        private float m_top9mmMayhemScore;
        private float m_topScooterShooterScore;
        private float m_topWichitaWipeoutScore; // AWOL Angel
        private int m_longestWheelie;
        private int m_longestStoppie;
        private int m_longest2Wheel;
        private float m_longestWheelieDist;
        private float m_longestStoppieDist;
        private float m_longest2WheelDist;
        private float m_longestFacePlantDist;
        private float m_autoPaintingBudget;
        private int m_propertyDestroyed;
        private int m_numPropertyOwned; // vc leftover
        private PlayerOutfitFlags m_unlockedCostumes; // doesn't actually unlock outfits, just shows them in stats
        private int m_bloodringKills; // vc leftover
        private int m_bloodringTime; // vc leftover
        private ObservableArray<byte> m_propertyOwned; // vc leftover
        private float m_highestChaseValue;
        private ObservableArray<int> m_fastestTimes; // vc leftover
        private ObservableArray<int> m_highestScores; // vc leftover
        private int m_bestPositions; // vc leftover
        private int m_killsSinceLastCheckpoint; // always 0 on save
        private int m_totalLegitimateKills;
        private string m_lastMissionPassedName;
        private int m_cheatedCount;
        private int m_carsSold;
        private int m_moneyMadeWithCarSales;
        private int m_bikesSold;
        private int m_moneyMadeWithBikeSales;
        private int m_numberOfExportedCars;
        private int m_totalNumberOfCarExport;
        private int m_highestLevelSlashTv;
        private int m_moneyMadeWithSlashTv;
        private int m_totalKillsOnSlashTv;
        private int m_packagesSmuggled; // beta/multiplayer?
        private int m_smugglersWasted; // beta/multiplayer?
        private int m_fastestSmugglingTime; // beta/multiplayer?
        private int m_moneyMadeInCoach; // beta/multiplayer?
        private int m_cashMadeCollectingTrash;
        private int m_hitmenKilled;
        private int m_highestGuardianAngelJusticeDished;
        private int m_guardianAngelMissionsPassed;
        private int m_guardianAngelHighestLevelInd;
        private int m_guardianAngelHighestLevelCom;
        private int m_guardianAngelHighestLevelSub;
        private int m_mostTimeLeftTrainRace;
        private int m_bestTimeGoGoFaggio;
        private int m_dirtBikeMostAir;
        private int m_highestTrainCashEarned; // bugged, doesn't show up in stats
        private int m_fastestHeliRaceTime; // beta/multiplayer?
        private int m_bestHeliRacePosition; // beta/multiplayer?
        private int m_numberOutfitChanges;
        private ObservableArray<int> m_bestBanditLapTimes;
        private ObservableArray<int> m_bestBanditPositions;
        private ObservableArray<int> m_bestStreetRacePositions;
        private ObservableArray<int> m_fastestStreetRaceLapTimes;
        private ObservableArray<int> m_fastestStreetRaceTimes;
        private ObservableArray<int> m_fastestDirtBikeLapTimes;
        private ObservableArray<int> m_fastestDirtBikeTimes;
        private ObservableArray<float> m_favoriteRadioStationList;

        public Stats()
        {
            m_pedsKilledOfThisType = ArrayHelper.CreateArray<int>(NumPedTypes);
            m_propertyOwned = ArrayHelper.CreateArray<byte>(NumProperties);
            m_fastestTimes = ArrayHelper.CreateArray<int>(NumFastestTimes);
            m_highestScores = ArrayHelper.CreateArray<int>(NumHighestScores);
            m_bestBanditLapTimes = ArrayHelper.CreateArray<int>(NumBanditRaces);
            m_bestBanditPositions = ArrayHelper.CreateArray<int>(NumBanditRaces);
            m_bestStreetRacePositions = ArrayHelper.CreateArray<int>(NumStreetRaces);
            m_fastestStreetRaceLapTimes = ArrayHelper.CreateArray<int>(NumStreetRaces);
            m_fastestStreetRaceTimes = ArrayHelper.CreateArray<int>(NumStreetRaces);
            m_fastestDirtBikeLapTimes = ArrayHelper.CreateArray<int>(NumDirtBikeRaces);
            m_fastestDirtBikeTimes = ArrayHelper.CreateArray<int>(NumDirtBikeRaces);
            m_favoriteRadioStationList = ArrayHelper.CreateArray<float>(NumRadioStationsMobile);
            m_lastMissionPassedName = "";
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            m_peopleKilledByPlayer = buf.ReadInt32();
            m_peopleKilledByOthers = buf.ReadInt32();
            m_carsExploded = buf.ReadInt32();
            m_boatsExploded = buf.ReadInt32();
            m_tyresPopped = buf.ReadInt32();
            m_roundsFiredByPlayer = buf.ReadInt32();
            m_pedsKilledOfThisType = buf.ReadArray<int>(NumPedTypes);
            m_helisDestroyed = buf.ReadInt32();
            m_progressMade = buf.ReadFloat();
            m_totalProgressInGame = buf.ReadFloat();
            m_kgsOfExplosivesUsed = buf.ReadInt32();
            m_bulletsThatHit = buf.ReadInt32();
            m_carsCrushed = buf.ReadInt32();
            m_headsPopped = buf.ReadInt32();
            m_wantedStarsAttained = buf.ReadInt32();
            m_wantedStarsEvaded = buf.ReadInt32();
            m_timesArrested = buf.ReadInt32();
            m_timesDied = buf.ReadInt32();
            m_daysPassed = buf.ReadInt32();
            m_safeHouseVisits = buf.ReadInt32();
            m_sprayings = buf.ReadInt32();
            m_maximumJumpDistance = buf.ReadFloat();
            m_maximumJumpHeight = buf.ReadFloat();
            m_maximumJumpFlips = buf.ReadInt32();
            m_maximumJumpSpins = buf.ReadInt32();
            m_bestStuntJump = buf.ReadInt32();
            m_numberOfUniqueJumpsFound = buf.ReadInt32();
            m_totalNumberOfUniqueJumps = buf.ReadInt32();
            m_missionsGiven = buf.ReadInt32();
            m_passengersDroppedOffWithTaxi = buf.ReadInt32();
            m_moneyMadeWithTaxi = buf.ReadInt32();
            m_industrialPassed = buf.ReadBool(4);
            m_commercialPassed = buf.ReadBool(4);
            m_suburbanPassed = buf.ReadBool(4);
            m_pamphletMissionPassed = buf.ReadBool(4);
            m_noMoreHurricanes = buf.ReadBool(4);
            m_distanceTravelledOnFoot = buf.ReadFloat();
            m_distanceTravelledByCar = buf.ReadFloat();
            m_distanceTravelledByBike = buf.ReadFloat();
            m_distanceTravelledByBoat = buf.ReadFloat();
            m_distanceTravelledByPlane = buf.ReadFloat();
            m_livesSavedWithAmbulance = buf.ReadInt32();
            m_criminalsCaught = buf.ReadInt32();
            m_firesExtinguished = buf.ReadInt32();
            m_highestLevelVigilanteMission = buf.ReadInt32();
            m_highestLevelAmbulanceMission = buf.ReadInt32();
            m_highestLevelFireMission = buf.ReadInt32();
            m_photosTaken = buf.ReadInt32();
            m_numberKillFrenziesPassed = buf.ReadInt32();
            m_maxSecondsOnCarnageLeft = buf.ReadInt32();
            m_maxKillsOnRcTriad = buf.ReadInt32();
            m_totalNumberKillFrenzies = buf.ReadInt32();
            m_totalNumberMissions = buf.ReadInt32();
            m_timesDrowned = buf.ReadInt32();
            m_seagullsKilled = buf.ReadInt32();
            m_weaponBudget = buf.ReadFloat();
            m_loanSharks = buf.ReadInt32();
            m_movieStunts = buf.ReadInt32();
            m_pizzasDelivered = buf.ReadFloat();
            m_noodlesDelivered = buf.ReadFloat();
            m_moneyMadeFromTourist = buf.ReadFloat();
            m_touristsTakenToSpots = buf.ReadFloat();
            m_garbagePickups = buf.ReadInt32();
            m_iceCreamSold = buf.ReadInt32();
            m_topShootingRangeScore = buf.ReadInt32();
            m_shootingRank = buf.ReadInt32();
            m_topScrapyardChallengeScore = buf.ReadFloat();
            m_top9mmMayhemScore = buf.ReadFloat();
            m_topScooterShooterScore = buf.ReadFloat();
            m_topWichitaWipeoutScore = buf.ReadFloat();
            m_longestWheelie = buf.ReadInt32();
            m_longestStoppie = buf.ReadInt32();
            m_longest2Wheel = buf.ReadInt32();
            m_longestWheelieDist = buf.ReadFloat();
            m_longestStoppieDist = buf.ReadFloat();
            m_longest2WheelDist = buf.ReadFloat();
            m_longestFacePlantDist = buf.ReadFloat();
            m_autoPaintingBudget = buf.ReadFloat();
            m_propertyDestroyed = buf.ReadInt32();
            m_numPropertyOwned = buf.ReadInt32();
            m_unlockedCostumes = (PlayerOutfitFlags) buf.ReadUInt16();
            m_bloodringKills = buf.ReadInt32();
            m_bloodringTime = buf.ReadInt32();
            m_propertyOwned = buf.ReadArray<byte>(NumProperties);
            m_highestChaseValue = buf.ReadFloat();
            m_fastestTimes = buf.ReadArray<int>(NumFastestTimes);
            m_highestScores = buf.ReadArray<int>(NumHighestScores);
            m_bestPositions = buf.ReadInt32();
            m_killsSinceLastCheckpoint = buf.ReadInt32();
            m_totalLegitimateKills = buf.ReadInt32();
            m_lastMissionPassedName = buf.ReadChars(LastMissionPassedNameLength);
            m_cheatedCount = buf.ReadInt32();
            m_carsSold = buf.ReadInt32();
            m_moneyMadeWithCarSales = buf.ReadInt32();
            m_bikesSold = buf.ReadInt32();
            m_moneyMadeWithBikeSales = buf.ReadInt32();
            m_numberOfExportedCars = buf.ReadInt32();
            m_totalNumberOfCarExport = buf.ReadInt32();
            m_highestLevelSlashTv = buf.ReadInt32();
            m_moneyMadeWithSlashTv = buf.ReadInt32();
            m_totalKillsOnSlashTv = buf.ReadInt32();
            m_packagesSmuggled = buf.ReadInt32();
            m_smugglersWasted = buf.ReadInt32();
            m_fastestSmugglingTime = buf.ReadInt32();
            m_moneyMadeInCoach = buf.ReadInt32();
            m_cashMadeCollectingTrash = buf.ReadInt32();
            m_hitmenKilled = buf.ReadInt32();
            m_highestGuardianAngelJusticeDished = buf.ReadInt32();
            m_guardianAngelMissionsPassed = buf.ReadInt32();
            m_guardianAngelHighestLevelInd = buf.ReadInt32();
            m_guardianAngelHighestLevelCom = buf.ReadInt32();
            m_guardianAngelHighestLevelSub = buf.ReadInt32();
            m_mostTimeLeftTrainRace = buf.ReadInt32();
            m_bestTimeGoGoFaggio = buf.ReadInt32();
            m_dirtBikeMostAir = buf.ReadInt32();
            m_highestTrainCashEarned = buf.ReadInt32();
            m_fastestHeliRaceTime = buf.ReadInt32();
            m_bestHeliRacePosition = buf.ReadInt32();
            m_numberOutfitChanges = buf.ReadInt32();
            m_bestBanditLapTimes = buf.ReadArray<int>(NumBanditRaces);
            m_bestBanditPositions = buf.ReadArray<int>(NumBanditRaces);
            m_bestStreetRacePositions = buf.ReadArray<int>(NumStreetRaces);
            m_fastestStreetRaceLapTimes = buf.ReadArray<int>(NumStreetRaces);
            m_fastestStreetRaceTimes = buf.ReadArray<int>(NumStreetRaces);
            m_fastestDirtBikeLapTimes = buf.ReadArray<int>(NumDirtBikeRaces);
            m_fastestDirtBikeTimes = buf.ReadArray<int>(NumDirtBikeRaces);
            m_favoriteRadioStationList = buf.ReadArray<float>(
                (param.IsMobile) ? NumRadioStationsMobile : NumRadioStations);

            Debug.Assert(buf.Offset == GetSize(param));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            buf.Write(m_peopleKilledByPlayer);
            buf.Write(m_peopleKilledByOthers);
            buf.Write(m_carsExploded);
            buf.Write(m_boatsExploded);
            buf.Write(m_tyresPopped);
            buf.Write(m_roundsFiredByPlayer);
            buf.Write(m_pedsKilledOfThisType, NumPedTypes);
            buf.Write(m_helisDestroyed);
            buf.Write(m_progressMade);
            buf.Write(m_totalProgressInGame);
            buf.Write(m_kgsOfExplosivesUsed);
            buf.Write(m_bulletsThatHit);
            buf.Write(m_carsCrushed);
            buf.Write(m_headsPopped);
            buf.Write(m_wantedStarsAttained);
            buf.Write(m_wantedStarsEvaded);
            buf.Write(m_timesArrested);
            buf.Write(m_timesDied);
            buf.Write(m_daysPassed);
            buf.Write(m_safeHouseVisits);
            buf.Write(m_sprayings);
            buf.Write(m_maximumJumpDistance);
            buf.Write(m_maximumJumpHeight);
            buf.Write(m_maximumJumpFlips);
            buf.Write(m_maximumJumpSpins);
            buf.Write(m_bestStuntJump);
            buf.Write(m_numberOfUniqueJumpsFound);
            buf.Write(m_totalNumberOfUniqueJumps);
            buf.Write(m_missionsGiven);
            buf.Write(m_passengersDroppedOffWithTaxi);
            buf.Write(m_moneyMadeWithTaxi);
            buf.Write(m_industrialPassed, 4);
            buf.Write(m_commercialPassed, 4);
            buf.Write(m_suburbanPassed, 4);
            buf.Write(m_pamphletMissionPassed, 4);
            buf.Write(m_noMoreHurricanes, 4);
            buf.Write(m_distanceTravelledOnFoot);
            buf.Write(m_distanceTravelledByCar);
            buf.Write(m_distanceTravelledByBike);
            buf.Write(m_distanceTravelledByBoat);
            buf.Write(m_distanceTravelledByPlane);
            buf.Write(m_livesSavedWithAmbulance);
            buf.Write(m_criminalsCaught);
            buf.Write(m_firesExtinguished);
            buf.Write(m_highestLevelVigilanteMission);
            buf.Write(m_highestLevelAmbulanceMission);
            buf.Write(m_highestLevelFireMission);
            buf.Write(m_photosTaken);
            buf.Write(m_numberKillFrenziesPassed);
            buf.Write(m_maxSecondsOnCarnageLeft);
            buf.Write(m_maxKillsOnRcTriad);
            buf.Write(m_totalNumberKillFrenzies);
            buf.Write(m_totalNumberMissions);
            buf.Write(m_timesDrowned);
            buf.Write(m_seagullsKilled);
            buf.Write(m_weaponBudget);
            buf.Write(m_loanSharks);
            buf.Write(m_movieStunts);
            buf.Write(m_pizzasDelivered);
            buf.Write(m_noodlesDelivered);
            buf.Write(m_moneyMadeFromTourist);
            buf.Write(m_touristsTakenToSpots);
            buf.Write(m_garbagePickups);
            buf.Write(m_iceCreamSold);
            buf.Write(m_topShootingRangeScore);
            buf.Write(m_shootingRank);
            buf.Write(m_topScrapyardChallengeScore);
            buf.Write(m_top9mmMayhemScore);
            buf.Write(m_topScooterShooterScore);
            buf.Write(m_topWichitaWipeoutScore);
            buf.Write(m_longestWheelie);
            buf.Write(m_longestStoppie);
            buf.Write(m_longest2Wheel);
            buf.Write(m_longestWheelieDist);
            buf.Write(m_longestStoppieDist);
            buf.Write(m_longest2WheelDist);
            buf.Write(m_longestFacePlantDist);
            buf.Write(m_autoPaintingBudget);
            buf.Write(m_propertyDestroyed);
            buf.Write(m_numPropertyOwned);
            buf.Write((ushort) m_unlockedCostumes);
            buf.Write(m_bloodringKills);
            buf.Write(m_bloodringTime);
            buf.Write(m_propertyOwned, NumProperties);
            buf.Write(m_highestChaseValue);
            buf.Write(m_fastestTimes, NumFastestTimes);
            buf.Write(m_highestScores, NumHighestScores);
            buf.Write(m_bestPositions);
            buf.Write(m_killsSinceLastCheckpoint);
            buf.Write(m_totalLegitimateKills);
            buf.Write(m_lastMissionPassedName, LastMissionPassedNameLength);
            buf.Write(m_cheatedCount);
            buf.Write(m_carsSold);
            buf.Write(m_moneyMadeWithCarSales);
            buf.Write(m_bikesSold);
            buf.Write(m_moneyMadeWithBikeSales);
            buf.Write(m_numberOfExportedCars);
            buf.Write(m_totalNumberOfCarExport);
            buf.Write(m_highestLevelSlashTv);
            buf.Write(m_moneyMadeWithSlashTv);
            buf.Write(m_totalKillsOnSlashTv);
            buf.Write(m_packagesSmuggled);
            buf.Write(m_smugglersWasted);
            buf.Write(m_fastestSmugglingTime);
            buf.Write(m_moneyMadeInCoach);
            buf.Write(m_cashMadeCollectingTrash);
            buf.Write(m_hitmenKilled);
            buf.Write(m_highestGuardianAngelJusticeDished);
            buf.Write(m_guardianAngelMissionsPassed);
            buf.Write(m_guardianAngelHighestLevelInd);
            buf.Write(m_guardianAngelHighestLevelCom);
            buf.Write(m_guardianAngelHighestLevelSub);
            buf.Write(m_mostTimeLeftTrainRace);
            buf.Write(m_bestTimeGoGoFaggio);
            buf.Write(m_dirtBikeMostAir);
            buf.Write(m_highestTrainCashEarned);
            buf.Write(m_fastestHeliRaceTime);
            buf.Write(m_bestHeliRacePosition);
            buf.Write(m_numberOutfitChanges);
            buf.Write(m_bestBanditLapTimes, NumBanditRaces);
            buf.Write(m_bestBanditPositions, NumBanditRaces);
            buf.Write(m_bestStreetRacePositions, NumStreetRaces);
            buf.Write(m_fastestStreetRaceLapTimes, NumStreetRaces);
            buf.Write(m_fastestStreetRaceTimes, NumStreetRaces);
            buf.Write(m_fastestDirtBikeLapTimes, NumDirtBikeRaces);
            buf.Write(m_fastestDirtBikeTimes, NumDirtBikeRaces);
            buf.Write(m_favoriteRadioStationList,
                (param.IsMobile) ? NumRadioStationsMobile : NumRadioStations);

            Debug.Assert(buf.Offset == GetSize(param));
        }

        protected override int GetSize(SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            if (param.IsMobile) return 0x385;
            if (param.IsPSP || param.IsPS2) return 0x381;
            throw SizeNotDefined(param);
        }
    }
}
