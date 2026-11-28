using GTASaveData.Interfaces;
using System;
using System.Diagnostics;
using System.IO;
using System.Numerics;

namespace GTASaveData.LCS
{
    [SaveData]
    public partial class Garage : SaveDataObject
    {
        private GarageType m_type;
        private GarageState m_state;
        private int m_maxStoredCars;
        private int m_unusedField;
        private bool m_closingWithoutTargetCar;
        private bool m_deactivated;
        private bool m_resprayHappened;
        private int m_targetModelIndex;
        private ulong m_door1Pointer;
        private ulong m_door2Pointer;
        private int m_door1PoolIndex;
        private int m_door2PoolIndex;
        private bool m_door1IsDummy;
        private bool m_door2IsDummy;
        private bool m_recreateDoorsOnNextRefresh;
        private bool m_rotatingDoor;
        private bool m_cameraFollowsPlayer;
        private Vector2 m_corner1;
        private float m_infZ;
        private Vector2 m_dir1;
        private Vector2 m_dir2;
        private float m_supZ;
        private Vector3 m_scriptGaragePos;
        private float m_scriptGarageAngle;
        private int m_unknown1;
        private int m_unknown2;
        private int m_unknown3;
        private int m_unknown4;
        private float m_dir1Len;
        private float m_dir2Len;
        private float m_infX;
        private float m_supX;
        private float m_infY;
        private float m_supY;
        private int m_timeCrusherCraneActivated;
        private int m_scriptTargetCar;
        private float m_doorPos;
        private float m_doorHeight;
        private float m_door1X;
        private float m_door1Y;
        private float m_door2X;
        private float m_door2Y;
        private float m_door1Z;
        private float m_door2Z;
        private int m_timeToStartAction;
        private int m_collectedCarState;
        private ulong m_targetCarPointer;
        private StoredCar m_storedCar;
        private bool m_initialized;
        private int m_multiplayerCar;
        private bool m_scriptGarageAcceptedCar;
        private bool m_locked;
        private int m_scriptGarageState;
        private bool m_scriptGarageStateChanging;

        public Garage()
        {
            m_storedCar = new StoredCar();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            if (param.IsPS2)
            {
                m_type = (GarageType) buf.ReadByte();
                m_state = (GarageState) buf.ReadByte();
                m_maxStoredCars = buf.ReadByte();
                buf.ReadByte(); // align
                m_unusedField = buf.ReadInt32();
                m_closingWithoutTargetCar = buf.ReadBool(4);
                m_deactivated = buf.ReadBool(4);
                m_resprayHappened = buf.ReadBool(4);
                m_targetModelIndex = buf.ReadInt32();
                m_door1Pointer = buf.ReadUInt32();
                m_door2Pointer = buf.ReadUInt32();
                m_door1PoolIndex = buf.ReadByte();
                m_door2PoolIndex = buf.ReadByte();
                buf.ReadByte(); // align
                buf.ReadByte(); // align
                m_door1IsDummy = buf.ReadBool(4);
                m_door2IsDummy = buf.ReadBool(4);
                m_recreateDoorsOnNextRefresh = buf.ReadBool(4);
                m_rotatingDoor = buf.ReadBool(4);
                m_cameraFollowsPlayer = buf.ReadBool(4);
                m_corner1 = buf.ReadStruct<Vector2>();
                m_infZ = buf.ReadFloat();
                m_dir1 = buf.ReadStruct<Vector2>();
                m_dir2 = buf.ReadStruct<Vector2>();
                m_supZ = buf.ReadFloat();
                m_scriptGaragePos = buf.ReadStruct<Vector3>();
                m_scriptGarageAngle = buf.ReadFloat();
                m_unknown1 = buf.ReadInt32();   // 0x68
                m_unknown2 = buf.ReadInt32();   // 0x6C
                m_unknown3 = buf.ReadInt32();   // 0x70
                m_dir1Len = buf.ReadFloat();
                m_dir2Len = buf.ReadFloat();
                m_infX = buf.ReadFloat();
                m_supX = buf.ReadFloat();
                m_infY = buf.ReadFloat();
                m_supY = buf.ReadFloat();
                m_timeCrusherCraneActivated = buf.ReadInt32();
                m_scriptTargetCar = buf.ReadInt32();
                m_doorPos = buf.ReadFloat();
                m_doorHeight = buf.ReadFloat();
                m_door1X = buf.ReadFloat();
                m_door1Y = buf.ReadFloat();
                m_door2X = buf.ReadFloat();
                m_door2Y = buf.ReadFloat();
                m_door1Z = buf.ReadFloat();
                m_door2Z = buf.ReadFloat();
                m_timeToStartAction = buf.ReadInt32();
                m_collectedCarState = buf.ReadInt32();
                m_targetCarPointer = buf.ReadUInt32();
                m_storedCar = buf.ReadObject<StoredCar>();
                m_initialized = buf.ReadBool(4);
                m_scriptGarageAcceptedCar = buf.ReadBool(4);
                m_locked = buf.ReadBool(4);
                m_scriptGarageState = buf.ReadInt32();
                m_scriptGarageStateChanging = buf.ReadBool(4);

                Debug.Assert(buf.Offset == 0x100);
            }
            else if (param.IsPSP)
            {
                m_type = (GarageType) buf.ReadByte();
                m_state = (GarageState) buf.ReadByte();
                m_maxStoredCars = buf.ReadByte();
                m_unusedField = buf.ReadByte();
                m_closingWithoutTargetCar = buf.ReadBool();
                m_deactivated = buf.ReadBool();
                m_resprayHappened = buf.ReadBool();
                buf.ReadByte(); // align
                m_targetModelIndex = buf.ReadInt32();
                m_door1Pointer = buf.ReadUInt32();
                m_door2Pointer = buf.ReadUInt32();
                m_door1PoolIndex = buf.ReadByte();
                m_door2PoolIndex = buf.ReadByte();
                m_door1IsDummy = buf.ReadBool();
                m_door2IsDummy = buf.ReadBool();
                m_recreateDoorsOnNextRefresh = buf.ReadBool();
                m_rotatingDoor = buf.ReadBool();
                m_cameraFollowsPlayer = buf.ReadBool();
                buf.ReadByte(); // align
                m_corner1 = buf.ReadStruct<Vector2>();
                m_infZ = buf.ReadFloat();
                m_dir1 = buf.ReadStruct<Vector2>();
                m_dir2 = buf.ReadStruct<Vector2>();
                m_supZ = buf.ReadFloat();
                m_scriptGaragePos = buf.ReadStruct<Vector3>();
                m_scriptGarageAngle = buf.ReadFloat();
                m_unknown1 = buf.ReadInt32();   // 0x4C
                m_unknown2 = buf.ReadInt32();   // 0x50
                m_dir1Len = buf.ReadFloat();
                m_dir2Len = buf.ReadFloat();
                m_infX = buf.ReadFloat();
                m_supX = buf.ReadFloat();
                m_infY = buf.ReadFloat();
                m_supY = buf.ReadFloat();
                m_timeCrusherCraneActivated = buf.ReadInt32();
                m_scriptTargetCar = buf.ReadInt32();
                m_doorPos = buf.ReadFloat();
                m_doorHeight = buf.ReadFloat();
                m_door1X = buf.ReadFloat();
                m_door1Y = buf.ReadFloat();
                m_door2X = buf.ReadFloat();
                m_door2Y = buf.ReadFloat();
                m_door1Z = buf.ReadFloat();
                m_door2Z = buf.ReadFloat();
                m_timeToStartAction = buf.ReadInt32();
                m_collectedCarState = buf.ReadByte();
                buf.ReadByte(); // align
                buf.ReadByte(); // align
                buf.ReadByte(); // align
                m_targetCarPointer = buf.ReadUInt32();
                m_storedCar = buf.ReadObject<StoredCar>();
                m_initialized = buf.ReadBool();
                buf.ReadByte(); // align
                buf.ReadByte(); // align
                buf.ReadByte(); // align
                m_multiplayerCar = buf.ReadInt32(); // extra on PSP
                m_scriptGarageAcceptedCar = buf.ReadBool();
                m_locked = buf.ReadBool();
                m_scriptGarageState = buf.ReadByte();
                m_scriptGarageStateChanging = buf.ReadBool();
                m_unknown3 = buf.ReadInt32();   // 0xD8
                m_unknown4 = buf.ReadInt32();   // 0xDC

                Debug.Assert(buf.Offset == 0xE0);
            }
            else if (param.IsMobile)
            {
                m_door1Pointer = buf.ReadUInt64();
                m_door2Pointer = buf.ReadUInt64();
                m_targetCarPointer = buf.ReadUInt64();
                m_storedCar = buf.ReadObject<StoredCar>();    // 0x18, unconfirmed, not referenced in game
                m_unknown1 = buf.ReadInt32();           // 0x44, unconfirmed, not referenced in game
                m_unknown2 = buf.ReadInt32();           // 0x48, unconfirmed, not referenced in game
                m_unknown3 = buf.ReadInt32();           // 0x4C, unconfirmed, not referenced in game
                m_scriptGaragePos = buf.ReadStruct<Vector3>();
                m_scriptGarageAngle = buf.ReadFloat();
                m_targetModelIndex = buf.ReadInt32();
                m_corner1 = buf.ReadStruct<Vector2>();
                m_infZ = buf.ReadFloat();
                m_dir1 = buf.ReadStruct<Vector2>();
                m_dir2 = buf.ReadStruct<Vector2>();
                m_supZ = buf.ReadFloat();
                m_unknown4 = buf.ReadInt32();   // 0x84
                m_dir1Len = buf.ReadFloat();
                m_dir2Len = buf.ReadFloat();
                m_infX = buf.ReadFloat();
                m_supX = buf.ReadFloat();
                m_infY = buf.ReadFloat();
                m_supY = buf.ReadFloat();
                m_timeCrusherCraneActivated = buf.ReadInt32();
                m_doorPos = buf.ReadFloat();
                m_doorHeight = buf.ReadFloat();
                m_door1X = buf.ReadFloat();
                m_door1Y = buf.ReadFloat();
                m_door2X = buf.ReadFloat();
                m_door2Y = buf.ReadFloat();
                m_door1Z = buf.ReadFloat();
                m_door2Z = buf.ReadFloat();
                m_timeToStartAction = buf.ReadInt32();
                m_type = (GarageType) buf.ReadByte();
                m_state = (GarageState) buf.ReadByte();
                m_maxStoredCars = buf.ReadByte();
                m_unusedField = buf.ReadByte();
                m_closingWithoutTargetCar = buf.ReadBool();
                m_deactivated = buf.ReadBool();
                m_resprayHappened = buf.ReadBool();
                m_door1PoolIndex = buf.ReadByte();
                m_door2PoolIndex = buf.ReadByte();
                m_door1IsDummy = buf.ReadBool();
                m_door2IsDummy = buf.ReadBool();
                m_recreateDoorsOnNextRefresh = buf.ReadBool();
                m_rotatingDoor = buf.ReadBool();
                m_cameraFollowsPlayer = buf.ReadBool();
                m_collectedCarState = buf.ReadByte();
                m_initialized = buf.ReadBool();
                m_scriptGarageAcceptedCar = buf.ReadBool();
                m_locked = buf.ReadBool();
                m_scriptGarageState = buf.ReadByte();
                m_scriptGarageStateChanging = buf.ReadBool();
                buf.ReadInt32();    // align (8-byte alignment)

                Debug.Assert(buf.Offset == 0xE0);
            }

            Debug.Assert(buf.Offset == SizeOf<Garage>(param));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            if (param.IsPS2)
            {
                buf.Write((byte) m_type);
                buf.Write((byte) m_state);
                buf.Write((byte) m_maxStoredCars);
                buf.Skip(1);    // align
                buf.Write(m_unusedField);
                buf.Write(m_closingWithoutTargetCar, 4);
                buf.Write(m_deactivated, 4);
                buf.Write(m_resprayHappened, 4);
                buf.Write(m_targetModelIndex);
                buf.Write((uint) m_door1Pointer);
                buf.Write((uint) m_door2Pointer);
                buf.Write((byte) m_door1PoolIndex);
                buf.Write((byte) m_door2PoolIndex);
                buf.Skip(2);    // align
                buf.Write(m_door1IsDummy, 4);
                buf.Write(m_door2IsDummy, 4);
                buf.Write(m_recreateDoorsOnNextRefresh, 4);
                buf.Write(m_rotatingDoor, 4);
                buf.Write(m_cameraFollowsPlayer, 4);
                buf.Write(m_corner1);
                buf.Write(m_infZ);
                buf.Write(m_dir1);
                buf.Write(m_dir2);
                buf.Write(m_supZ);
                buf.Write(m_scriptGaragePos);
                buf.Write(m_scriptGarageAngle);
                buf.Write(m_unknown1);
                buf.Write(m_unknown2);
                buf.Write(m_unknown3);
                buf.Write(m_dir1Len);
                buf.Write(m_dir2Len);
                buf.Write(m_infX);
                buf.Write(m_supX);
                buf.Write(m_infY);
                buf.Write(m_supY);
                buf.Write(m_timeCrusherCraneActivated);
                buf.Write(m_scriptTargetCar);
                buf.Write(m_doorPos);
                buf.Write(m_doorHeight);
                buf.Write(m_door1X);
                buf.Write(m_door1Y);
                buf.Write(m_door2X);
                buf.Write(m_door2Y);
                buf.Write(m_door1Z);
                buf.Write(m_door2Z);
                buf.Write(m_timeToStartAction);
                buf.Write(m_collectedCarState);
                buf.Write((uint) m_targetCarPointer);
                buf.Write(m_storedCar);
                buf.Write(m_initialized, 4);
                buf.Write(m_scriptGarageAcceptedCar, 4);
                buf.Write(m_locked, 4);
                buf.Write(m_scriptGarageState);
                buf.Write(m_scriptGarageStateChanging, 4);

                Debug.Assert(buf.Offset == 0x100);
            }
            else if (param.IsPSP)
            {
                buf.Write((byte) m_type);
                buf.Write((byte) m_state);
                buf.Write((byte) m_maxStoredCars);
                buf.Write((byte) m_unusedField);
                buf.Write(m_closingWithoutTargetCar);
                buf.Write(m_deactivated);
                buf.Write(m_resprayHappened);
                buf.Skip(1);    // align
                buf.Write(m_targetModelIndex);
                buf.Write((uint) m_door1Pointer);
                buf.Write((uint) m_door2Pointer);
                buf.Write((byte) m_door1PoolIndex);
                buf.Write((byte) m_door2PoolIndex);
                buf.Write(m_door1IsDummy);
                buf.Write(m_door2IsDummy);
                buf.Write(m_recreateDoorsOnNextRefresh);
                buf.Write(m_rotatingDoor);
                buf.Write(m_cameraFollowsPlayer);
                buf.Skip(1);    // align
                buf.Write(m_corner1);
                buf.Write(m_infZ);
                buf.Write(m_dir1);
                buf.Write(m_dir2);
                buf.Write(m_supZ);
                buf.Write(m_scriptGaragePos);
                buf.Write(m_scriptGarageAngle);
                buf.Write(m_unknown1);
                buf.Write(m_unknown2);
                buf.Write(m_dir1Len);
                buf.Write(m_dir2Len);
                buf.Write(m_infX);
                buf.Write(m_supX);
                buf.Write(m_infY);
                buf.Write(m_supY);
                buf.Write(m_timeCrusherCraneActivated);
                buf.Write(m_scriptTargetCar);
                buf.Write(m_doorPos);
                buf.Write(m_doorHeight);
                buf.Write(m_door1X);
                buf.Write(m_door1Y);
                buf.Write(m_door2X);
                buf.Write(m_door2Y);
                buf.Write(m_door1Z);
                buf.Write(m_door2Z);
                buf.Write(m_timeToStartAction);
                buf.Write((byte) m_collectedCarState);
                buf.Skip(3);    // align
                buf.Write((uint) m_targetCarPointer);
                buf.Write(m_storedCar);
                buf.Write(m_initialized);
                buf.Skip(3);    // align
                buf.Write(m_multiplayerCar);
                buf.Write(m_scriptGarageAcceptedCar);
                buf.Write(m_locked);
                buf.Write((byte) m_scriptGarageState);
                buf.Write(m_scriptGarageStateChanging);
                buf.Write(m_unknown3);
                buf.Write(m_unknown4);

                Debug.Assert(buf.Offset == 0xE0);
            }
            else if (param.IsMobile)
            {
                buf.Write(m_door1Pointer);
                buf.Write(m_door2Pointer);
                buf.Write(m_targetCarPointer);
                buf.Write(m_storedCar);
                buf.Write(m_unknown1);
                buf.Write(m_unknown2);
                buf.Write(m_unknown3);
                buf.Write(m_scriptGaragePos);
                buf.Write(m_scriptGarageAngle);
                buf.Write(m_targetModelIndex);
                buf.Write(m_corner1);
                buf.Write(m_infZ);
                buf.Write(m_dir1);
                buf.Write(m_dir2);
                buf.Write(m_supZ);
                buf.Write(m_unknown4);
                buf.Write(m_dir1Len);
                buf.Write(m_dir2Len);
                buf.Write(m_infX);
                buf.Write(m_supX);
                buf.Write(m_infY);
                buf.Write(m_supY);
                buf.Write(m_timeCrusherCraneActivated);
                buf.Write(m_doorPos);
                buf.Write(m_doorHeight);
                buf.Write(m_door1X);
                buf.Write(m_door1Y);
                buf.Write(m_door2X);
                buf.Write(m_door2Y);
                buf.Write(m_door1Z);
                buf.Write(m_door2Z);
                buf.Write(m_timeToStartAction);
                buf.Write((byte) m_type);
                buf.Write((byte) m_state);
                buf.Write((byte) m_maxStoredCars);
                buf.Write((byte) m_unusedField);
                buf.Write(m_closingWithoutTargetCar);
                buf.Write(m_deactivated);
                buf.Write(m_resprayHappened);
                buf.Write((byte) m_door1PoolIndex);
                buf.Write((byte) m_door2PoolIndex);
                buf.Write(m_door1IsDummy);
                buf.Write(m_door2IsDummy);
                buf.Write(m_recreateDoorsOnNextRefresh);
                buf.Write(m_rotatingDoor);
                buf.Write(m_cameraFollowsPlayer);
                buf.Write((byte) m_collectedCarState);
                buf.Write(m_initialized);
                buf.Write(m_scriptGarageAcceptedCar);
                buf.Write(m_locked);
                buf.Write((byte) m_scriptGarageState);
                buf.Write(m_scriptGarageStateChanging);
                buf.Align(8);

                Debug.Assert(buf.Offset == 0xE0);
            }

            Debug.Assert(buf.Offset == SizeOf<Garage>(param));
        }

        protected override int GetSize(SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            if (param.IsPS2) return 0x100;
            if (param.IsPSP || param.IsMobile) return 0xE0;
            throw SizeNotDefined(param);
        }
    }

    public enum GarageState
    {
        Closed,
        Opened,
        Closing,
        Opening,
        OpenedContainsCar,
        ClosedAfterDropOff
    }

    public enum GarageType
    {
        None,
        Mission,
        BombShop1,
        BombShop2,
        BombShop3,
        Respray,
        CollectorsItems,
        CollectSpecificCars,
        CollectCars1,
        CollectCars2,
        CollectCars3,
        ForCarToComeOutOf,
        CrateGarage,
        Crusher,
        MissionKeepCar,
        ForScriptToOpen,
        Hideout1,
        Hideout2,
        Hideout3,
        ForScriptToOpenAndClose,
        KeepsOpeningForSpecificCar,
        MissionKeepCarRemainClosed,
        CollectCars4,
        ForScriptToOpenForCar,
    }
}
