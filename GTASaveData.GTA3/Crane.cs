using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class Crane : SaveDataObject
    {
        private uint m_handle;
        private uint m_hookHandle;
        private int m_audioHandle;
        private float m_pickupX1;
        private float m_pickupX2;
        private float m_pickupY1;
        private float m_pickupY2;
        private Vector3 m_dropoffTarget;
        private float m_dropoffHeading;
        private float m_pickupAngle;
        private float m_dropoffAngle;
        private float m_pickupDistance;
        private float m_dropoffDistance;
        private float m_pickupHeight;
        private float m_dropoffHeight;
        private float m_hookAngle;
        private float m_hookDistance;
        private float m_hookHeight;
        private Vector3 m_hookInitialPosition;
        private Vector3 m_hookCurrentPosition;
        private Vector2 m_hookVelocity;
        private uint m_vehiclePickedUpHandle;
        private uint m_timeForNextCheck;
        private CraneStatus m_status;
        private CraneState m_state;
        private byte m_vehiclesCollected;
        private bool m_isCrusher;
        private bool m_isMilitaryCrane;
        private bool m_wasMilitaryCrane;
        private bool m_isTop;       // model is cranetopa or cranetopb

        public Crane()
        {
            m_dropoffTarget = new Vector3();
            m_hookInitialPosition = new Vector3();
            m_hookCurrentPosition = new Vector3();
            m_hookVelocity = new Vector2();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_handle = buf.ReadUInt32();
            m_hookHandle = buf.ReadUInt32();
            m_audioHandle = buf.ReadInt32();
            m_pickupX1 = buf.ReadFloat();
            m_pickupX2 = buf.ReadFloat();
            m_pickupY1 = buf.ReadFloat();
            m_pickupY2 = buf.ReadFloat();
            m_dropoffTarget = buf.ReadStruct<Vector3>();
            m_dropoffHeading = buf.ReadFloat();
            m_pickupAngle = buf.ReadFloat();
            m_dropoffAngle = buf.ReadFloat();
            m_pickupDistance = buf.ReadFloat();
            m_dropoffDistance = buf.ReadFloat();
            m_pickupHeight = buf.ReadFloat();
            m_dropoffHeight = buf.ReadFloat();
            m_hookAngle = buf.ReadFloat();
            m_hookDistance = buf.ReadFloat();
            m_hookHeight = buf.ReadFloat();
            m_hookInitialPosition = buf.ReadStruct<Vector3>();
            m_hookCurrentPosition = buf.ReadStruct<Vector3>();
            m_hookVelocity = buf.ReadStruct<Vector2>();
            m_vehiclePickedUpHandle = buf.ReadUInt32();
            m_timeForNextCheck = buf.ReadUInt32();
            m_status = (CraneStatus) buf.ReadByte();
            m_state = (CraneState) buf.ReadByte();
            m_vehiclesCollected = buf.ReadByte();
            m_isCrusher = buf.ReadBool();
            m_isMilitaryCrane = buf.ReadBool();
            m_wasMilitaryCrane = buf.ReadBool();
            m_isTop = buf.ReadBool();
            buf.Skip(1);

            Debug.Assert(buf.Offset == SizeOf<Crane>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write(m_handle);
            buf.Write(m_hookHandle);
            buf.Write(m_audioHandle);
            buf.Write(m_pickupX1);
            buf.Write(m_pickupX2);
            buf.Write(m_pickupY1);
            buf.Write(m_pickupY2);
            buf.Write(m_dropoffTarget);
            buf.Write(m_dropoffHeading);
            buf.Write(m_pickupAngle);
            buf.Write(m_dropoffAngle);
            buf.Write(m_pickupDistance);
            buf.Write(m_dropoffDistance);
            buf.Write(m_pickupHeight);
            buf.Write(m_dropoffHeight);
            buf.Write(m_hookAngle);
            buf.Write(m_hookDistance);
            buf.Write(m_hookHeight);
            buf.Write(m_hookInitialPosition);
            buf.Write(m_hookCurrentPosition);
            buf.Write(m_hookVelocity);
            buf.Write(m_vehiclePickedUpHandle);
            buf.Write(m_timeForNextCheck);
            buf.Write((byte) m_status);
            buf.Write((byte) m_state);
            buf.Write(m_vehiclesCollected);
            buf.Write(m_isCrusher);
            buf.Write(m_isMilitaryCrane);
            buf.Write(m_wasMilitaryCrane);
            buf.Write(m_isTop);
            buf.Skip(1);

            Debug.Assert(buf.Offset == SizeOf<Crane>());
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x80;
        }
    }
}
