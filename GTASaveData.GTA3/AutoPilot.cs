using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class AutoPilot : SaveDataObject
    {
        private int m_currRouteNode;
        private int m_nextRouteNode;
        private int m_prevRouteNode;
        private uint m_timeEnteredCurve;
        private uint m_timeToSpendOnCurrentCurve;
        private int m_currPathNodeInfo;
        private int m_nextPathNodeInfo;
        private int m_prevPathNodeInfo;
        private uint m_antiReverseTimer;
        private uint m_timeToStartMission;
        private byte m_prevDirection;
        private byte m_currDirection;
        private byte m_nextDirection;
        private byte m_currLane;
        private byte m_nextLane;
        private CarDrivingStyle m_drivingStyle;
        private CarMission m_mission;
        private CarTempAction m_tempAction;
        private uint m_timeTempAction;
        private float m_maxTrafficSpeed;
        private byte m_cruiseSpeed;
        private bool m_slowedDownByCars;
        private bool m_slowedDownByPeds;
        private bool m_stayInCurrentLevel;
        private bool m_stayInFastLane;
        private bool m_ignorePathFinding;
        private Vector3 m_destination;
        private short m_pathFindNodesCount;

        public AutoPilot()
        {
            m_timeToSpendOnCurrentCurve = 1000;
            m_nextDirection = 1;
            m_cruiseSpeed = 10;
            m_maxTrafficSpeed = 10;
            m_destination = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_currRouteNode = buf.ReadInt32();
            m_nextRouteNode = buf.ReadInt32();
            m_prevRouteNode = buf.ReadInt32();
            m_timeEnteredCurve = buf.ReadUInt32();
            m_timeToSpendOnCurrentCurve = buf.ReadUInt32();
            m_currPathNodeInfo = buf.ReadInt32();
            m_nextPathNodeInfo = buf.ReadInt32();
            m_prevPathNodeInfo = buf.ReadInt32();
            m_antiReverseTimer = buf.ReadUInt32();
            m_timeToStartMission = buf.ReadUInt32();
            m_prevDirection = buf.ReadByte();
            m_currDirection = buf.ReadByte();
            m_nextDirection = buf.ReadByte();
            m_currLane = buf.ReadByte();
            m_nextLane = buf.ReadByte();
            m_drivingStyle = (CarDrivingStyle) buf.ReadByte();
            m_mission = (CarMission) buf.ReadByte();
            m_tempAction = (CarTempAction) buf.ReadByte();
            m_timeTempAction = buf.ReadUInt32();
            m_maxTrafficSpeed = buf.ReadFloat();
            m_cruiseSpeed = buf.ReadByte();
            byte flags = buf.ReadByte();
            m_slowedDownByCars = (flags & 0x01) != 0;
            m_slowedDownByPeds = (flags & 0x02) != 0;
            m_stayInCurrentLevel = (flags & 0x04) != 0;
            m_stayInFastLane = (flags & 0x08) != 0;
            m_ignorePathFinding = (flags & 0x10) != 0;
            buf.Skip(2);
            m_destination = buf.ReadStruct<Vector3>();
            buf.Skip(32);
            m_pathFindNodesCount = buf.ReadInt16();
            buf.Skip(6);

            Debug.Assert(buf.Offset == SizeOf<AutoPilot>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_currRouteNode);
            buf.Write(m_nextRouteNode);
            buf.Write(m_prevRouteNode);
            buf.Write(m_timeEnteredCurve);
            buf.Write(m_timeToSpendOnCurrentCurve);
            buf.Write(m_currPathNodeInfo);
            buf.Write(m_nextPathNodeInfo);
            buf.Write(m_prevPathNodeInfo);
            buf.Write(m_antiReverseTimer);
            buf.Write(m_timeToStartMission);
            buf.Write(m_prevDirection);
            buf.Write(m_currDirection);
            buf.Write(m_nextDirection);
            buf.Write(m_currLane);
            buf.Write(m_nextLane);
            buf.Write((byte) m_drivingStyle);
            buf.Write((byte) m_mission);
            buf.Write((byte) m_tempAction);
            buf.Write(m_timeTempAction);
            buf.Write(m_maxTrafficSpeed);
            buf.Write(m_cruiseSpeed);
            byte flags = 0;
            if (SlowedDownByCars) flags |= 0x01;
            if (SlowedDownByPeds) flags |= 0x02;
            if (StayInCurrentLevel) flags |= 0x04;
            if (StayInFastLane) flags |= 0x08;
            if (IgnorePathFinding) flags |= 0x10;
            buf.Write(flags);
            buf.Skip(2);
            buf.Write(m_destination);
            buf.Skip(32);
            buf.Write(m_pathFindNodesCount);
            buf.Skip(6);

            Debug.Assert(buf.Offset == SizeOf<AutoPilot>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x70;
        }
    }

    public enum CarDrivingStyle : byte
    {
        StopForCars,
        SlowDownForCars,
        AvoidCars,
        PloughThrough,
        StopForCarsIgnoreLights
    }

    public enum CarMission : byte
    {
        None,
        Cruise,
        RamPlayerFar,
        RamPlayerNear,
        BlockPlayerFar,
        BlockPlayerNear,
        BlockPlayerHandBrakeStop,
        WaitForDeletion,
        GotoCoords,
        GotoCoordsStraight,
        EmergencyVehicleStop,
        StopForever,
        GotoCoordsAccurate,
        GotoCoordsStraightAccurate,
        GotoCoordsAsTheCrowFlies,
        RamCarFar,
        RamCarNear,
        BlockCarFar,
        BlockCarClose,
        BlockCarHandBrakeStop
    }

    public enum CarTempAction : byte
    {
        None,
        Wait,
        Reverse,
        HandBrakeLeft,
        HandBrakeRight,
        HandBrake,
        TurnLeft,
        TurnRight,
        GoStraight,
        SwerveLeft,
        SwerveRight
    }
}