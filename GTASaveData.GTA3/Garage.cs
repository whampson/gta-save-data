using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.GTA3
{
    /// <summary>
    /// A script-controlled garage.
    /// </summary>
    /// <remarks>
    /// There are a lot of useless fields in this class. Be sure to read the
    /// documentation.
    /// </remarks>
    [SaveData]
    public partial class Garage : SaveDataObject
    {
        /// <summary>
        /// The garage type.
        /// </summary>
        private GarageType m_type;

        /// <summary>
        /// The current garage state.
        /// </summary>
        /// <remarks>
        /// Is almost always <see cref="GarageState.Opened"/> or <see cref="GarageState.FullyClosed"/>
        /// in a saved game.
        /// </remarks>
        private GarageState m_state;

        /// <summary>
        /// An unused field. Does nothing in-game.
        /// </summary>
        private bool m_field02h;    // not used by game

        /// <summary>
        /// Name is self-explanatory. Pretty much useless in a save file.
        /// </summary>
        private bool m_closingWithoutTargetCar;

        /// <summary>
        /// Gets or sets whether this garage is deactivated.
        /// </summary>
        /// <remarks>
        /// Garages must be activated in order to be used.
        /// </remarks>
        private bool m_deactivated;

        /// <summary>
        /// Name is self-explanatory. Pretty much useless in a save file.
        /// </summary>
        private bool m_resprayHappened;

        /// <summary>
        /// Gets or sets the vehicle model that this garage should accept.
        /// </summary>
        /// <remarks>
        /// Only used for <see cref="GarageType.CollectSpecificCars"/>.
        /// </remarks>
        private int m_targetModelIndex;

        /// <summary>
        /// The pointer of the <c>CEntity</c> object used for door #1.
        /// </summary>
        /// <remarks>
        /// This value is zeroed when the game loads, making it useless in save files.
        /// </remarks>
        [SaveDataPropertyName("Door1Pointer")]
        private uint m_pDoor1;      // zeroed on load

        /// <summary>
        /// The pointer of the <c>CEntity</c> object used for door #2.
        /// </summary>
        /// <remarks>
        /// This value is zeroed when the game loads, making it useless in save files.
        /// </remarks>
        [SaveDataPropertyName("Door2Pointer")]
        private uint m_pDoor2;      // zeroed on load

        /// <summary>
        /// Pool index for the <c>CEntity</c> object for door #1.
        /// Pretty much useless in a save file.
        /// </summary>
        private byte m_door1Handle;

        /// <summary>
        /// Pool index for the <c>CEntity</c> object for door #1.
        /// Pretty much useless in a save file.
        /// </summary>
        private byte m_door2Handle;

        /// <summary>
        /// Indicates whether the <c>CEntity</c> object for door #1 is stored
        /// in the object pool or dummy pool. Pretty much useless in a save file.
        /// </summary>
        [SaveDataPropertyName("Door1IsDummy")]
        private bool m_isDoor1Dummy;

        /// <summary>
        /// Indicates whether the <c>CEntity</c> object for door #2 is stored
        /// in the object pool or dummy pool. Pretty much useless in a save file.
        /// </summary>
        [SaveDataPropertyName("Door2IsDummy")]
        private bool m_isDoor2Dummy;

        /// <summary>
        /// Useless field, set to <c>true</c> when the game loads.
        /// </summary>
        private bool m_recreateDoorOnNextRefresh;   // set to true on load

        /// <summary>
        /// Indicates whether this garage has a rotating door.
        /// </summary>
        /// <seealso cref="SetDoorToRotate(bool)"/>.
        [SaveDataPropertyName("RotatingDoor")]
        private bool m_rotatedDoor;

        /// <summary>
        /// Indicates whether the camera should stay attached to the player
        /// when the player enters the garage.
        /// </summary>
        private bool m_cameraFollowsPlayer;

        /// <summary>
        /// Minor X-coordinate of garage cube.
        /// </summary>
        /// <seealso cref="GetPositionMinor"/>
        private float m_x1;

        /// <summary>
        /// Major X-coordinate of garage cube.
        /// </summary>
        /// <seealso cref="GetPositionMajor"/>
        private float m_x2;

        /// <summary>
        /// Minor Y-coordinate of garage cube.
        /// </summary>
        /// <seealso cref="GetPositionMinor"/>
        private float m_y1;

        /// <summary>
        /// Major Y-coordinate of garage cube.
        /// </summary>
        /// <seealso cref="GetPositionMajor"/>
        private float m_y2;

        /// <summary>
        /// Minor Z-coordinate of garage cube.
        /// </summary>
        /// <seealso cref="GetPositionMinor"/>
        private float m_z1;

        /// <summary>
        /// Major Z-coordinate of garage cube.
        /// </summary>
        /// <seealso cref="GetPositionMajor"/>
        private float m_z2;

        /// <summary>
        /// Current door-open position.
        /// </summary>
        [SaveDataPropertyName("DoorPosition")]
        private float m_doorOpenOffset;

        /// <summary>
        /// Maximum door-open height.
        /// </summary>
        [SaveDataPropertyName("DoorHeight")]
        private float m_doorOpenMax;

        /// <summary>
        /// Door #1 X-coordinate.
        /// </summary>
        private float m_door1X;

        /// <summary>
        /// Door #1 Y-coordinate.
        /// </summary>
        private float m_door1Y;

        /// <summary>
        /// Door #2 X-coordinate.
        /// </summary>
        private float m_door2X;

        /// <summary>
        /// Door #2 Y-coordinate.
        /// </summary>
        private float m_door2Y;

        /// <summary>
        /// Door #1 Z-coordinate.
        /// </summary>
        private float m_door1Z;

        /// <summary>
        /// Door #2 Z-coordinate.
        /// </summary>
        private float m_door2Z;

        /// <summary>
        /// Time at which to open garage after respray, bomb fitting, crusher, etc.
        /// Pretty much useless in a saved game.
        /// </summary>
        [SaveDataPropertyName("Timer")]
        private uint m_timeToStartAction;

        /// <summary>
        /// Unused bitmask for collected cars. Probably a scrapped feature or
        /// early import/export implementation. Utterly useless.
        /// </summary>
        private byte m_collectedCarsState;

        /// <summary>
        /// <c>CVehicle</c> pointer for cars delivered to the garage.
        /// Useless in a saved game.
        /// </summary>
        [SaveDataPropertyName("TargetCarPointer")]
        private uint m_pTargetCar;  // zeroed on load

        /// <summary>
        /// An unused field. Does nothing in-game.
        /// </summary>
        private int m_field96h; // not used by game

        /// <summary>
        /// An unused field. Does nothing in-game.
        /// </summary>
        private StoredCar m_storedCar; // not used by game

        public Garage()
        {
            m_storedCar = new StoredCar();
        }

        /// <summary>
        /// Gets a value indicating whether this garage is valid.
        /// </summary>
        public bool IsUsed()
        {
            return Type != GarageType.None;
        }

        /// <summary>
        /// Gets a value indicating whether this garage is currently closed.
        /// </summary>
        public bool IsClosed()
        {
            return State == GarageState.FullyClosed || State == GarageState.ClosedContainsCar;
        }

        /// <summary>
        /// Gets a value indicating whether this garage is currently open.
        /// </summary>
        public bool IsOpen()
        {
            return State == GarageState.Opened || State == GarageState.OpenedContainsCar;
        }

        /// <summary>
        /// Sets the door to rotate or move vertically.
        /// </summary>
        /// <remarks>
        /// Most garage doors in GTA3 do not rotate, and rotating doors seems to only work
        /// properly for west-facing garages. Setting the door to rotate may cause some weird
        /// door behavior. You've been warned!
        /// </remarks>
        public void SetDoorToRotate(bool rotate)
        {
            if (RotatingDoor == rotate)
            {
                return;
            }

            RotatingDoor = rotate;
            if (rotate)
            {
                DoorHeight /= 2.0f;
                DoorHeight -= 0.1f;
            }
            else
            {
                DoorHeight += 0.1f;
                DoorHeight *= 2.0f;
            }
        }

        /// <summary>
        /// Gets the X-coordinate of the center of the garage cube.
        /// </summary>
        public float GetCenterX()
        {
            return (X1 + X2) / 2.0f;
        }

        /// <summary>
        /// Gets the Y-coordinate of the center of the garage cube.
        /// </summary>
        public float GetCenterY()
        {
            return (Y1 + Y2) / 2.0f;
        }

        /// <summary>
        /// Gets the minor (min) corner position of the garage cube.
        /// </summary>
        /// <returns></returns>
        public Vector3 GetPositionMinor()
        {
            return new Vector3(X1, Y1, Z1);
        }

        /// <summary>
        /// Gets the major (max) corner position of the garage cube.
        /// </summary>
        /// <returns></returns>
        public Vector3 GetPositionMajor()
        {
            return new Vector3(X2, Y2, Z2);
        }

        /// <summary>
        /// Sets the garage cube position.
        /// </summary>
        public void SetPosition(Vector3 p1, Vector3 p2)
        {
            X1 = Math.Min(p1.X, p2.X);
            X2 = Math.Max(p1.X, p2.X);
            Y1 = Math.Min(p1.Y, p2.Y);
            Y2 = Math.Max(p1.Y, p2.Y);
            Z1 = Math.Min(p1.Z, p2.Z);
            Z2 = Math.Max(p1.Z, p2.Z);
        }

        /// <summary>
        /// Gets the position of door #1.
        /// </summary>
        public Vector3 GetDoor1Position()
        {
            return new Vector3(Door1X, Door1Y, Door1Z);
        }

        /// <summary>
        /// Gets the position of door #2.
        /// </summary>
        public Vector3 GetDoor2Position()
        {
            return new Vector3(Door2X, Door2Y, Door2Z);
        }

        /// <summary>
        /// Sets the position of door #1.
        /// </summary>
        public void SetDoor1Position(Vector3 p)
        {
            Door1X = p.X;
            Door1Y = p.Y;
            Door1Z = p.Z;
        }

        /// <summary>
        /// Sets the position of door #2.
        /// </summary>
        public void SetDoor2Position(Vector3 p)
        {
            Door2X = p.X;
            Door2Y = p.Y;
            Door2Z = p.Z;
        }

        /// <summary>
        /// Checks whether the given 3D point is within the garage cube.
        /// </summary>
        public bool IsPointWithinGarage(Vector3 p)
        {
            return IsUsed()
                && p.X > X1 && p.X < X2
                && p.Y > Y1 && p.Y < Y2
                && p.Z > Z1 && p.Z < Z2;
        }

        /// <summary>
        /// Checks whether the given sphere intersects the garage cube.
        /// </summary>
        public bool IsGarageWithinSphere(Vector3 p, float r)
        {
            float x = Math.Max(X1, Math.Min(p.X, X2));
            float y = Math.Max(Y1, Math.Min(p.Y, Y2));
            float z = Math.Max(Z1, Math.Min(p.Z, Z2));

            float dx = x - p.X;
            float dy = y - p.Y;
            float dz = z - p.Z;

            return (dx * dx + dy * dy + dz * dz) <= r * r;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            m_type = (GarageType) buf.ReadByte();
            m_state = (GarageState) buf.ReadByte();
            m_field02h = buf.ReadBool();
            m_closingWithoutTargetCar = buf.ReadBool();
            m_deactivated = buf.ReadBool();
            m_resprayHappened = buf.ReadBool();
            buf.Skip(2);
            m_targetModelIndex = buf.ReadInt32();
            m_pDoor1 = buf.ReadUInt32();
            m_pDoor2 = buf.ReadUInt32();
            m_door1Handle = buf.ReadByte();
            m_door2Handle = buf.ReadByte();
            m_isDoor1Dummy = buf.ReadBool();
            m_isDoor2Dummy = buf.ReadBool();
            m_recreateDoorOnNextRefresh = buf.ReadBool();
            m_rotatedDoor = buf.ReadBool();
            m_cameraFollowsPlayer = buf.ReadBool();
            buf.Skip(1);
            m_x1 = buf.ReadFloat();
            m_x2 = buf.ReadFloat();
            m_y1 = buf.ReadFloat();
            m_y2 = buf.ReadFloat();
            m_z1 = buf.ReadFloat();
            m_z2 = buf.ReadFloat();
            m_doorOpenOffset = buf.ReadFloat();
            m_doorOpenMax = buf.ReadFloat();
            m_door1X = buf.ReadFloat();
            m_door1Y = buf.ReadFloat();
            m_door2X = buf.ReadFloat();
            m_door2Y = buf.ReadFloat();
            m_door1Z = buf.ReadFloat();
            m_door2Z = buf.ReadFloat();
            m_timeToStartAction = buf.ReadUInt32();
            m_collectedCarsState = buf.ReadByte();
            buf.Skip(3);
            m_pTargetCar = buf.ReadUInt32();
            m_field96h = buf.ReadInt32();
            m_storedCar = buf.ReadObject<StoredCar>();

            Debug.Assert(buf.Offset == SizeOf<Garage>(prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            buf.Write((byte) m_type);
            buf.Write((byte) m_state);
            buf.Write(m_field02h);
            buf.Write(m_closingWithoutTargetCar);
            buf.Write(m_deactivated);
            buf.Write(m_resprayHappened);
            buf.Skip(2);
            buf.Write(m_targetModelIndex);
            buf.Write(m_pDoor1);
            buf.Write(m_pDoor2);
            buf.Write(m_door1Handle);
            buf.Write(m_door2Handle);
            buf.Write(m_isDoor1Dummy);
            buf.Write(m_isDoor2Dummy);
            buf.Write(m_recreateDoorOnNextRefresh);
            buf.Write(m_rotatedDoor);
            buf.Write(m_cameraFollowsPlayer);
            buf.Skip(1);
            buf.Write(m_x1);
            buf.Write(m_x2);
            buf.Write(m_y1);
            buf.Write(m_y2);
            buf.Write(m_z1);
            buf.Write(m_z2);
            buf.Write(m_doorOpenOffset);
            buf.Write(m_doorOpenMax);
            buf.Write(m_door1X);
            buf.Write(m_door1Y);
            buf.Write(m_door2X);
            buf.Write(m_door2Y);
            buf.Write(m_door1Z);
            buf.Write(m_door2Z);
            buf.Write(m_timeToStartAction);
            buf.Write(m_collectedCarsState);
            buf.Skip(3);
            buf.Write(m_pTargetCar);
            buf.Write(m_field96h);
            buf.Write(m_storedCar);

            Debug.Assert(buf.Offset == SizeOf<Garage>(prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            return 0x8C;
        }
    }
}
