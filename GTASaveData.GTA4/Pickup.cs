using GTASaveData.Interfaces;
using System;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.GTA4
{
    public enum ObjectType : short
    {
        // weapons
        w_nstick = 3,               // probably not used as pickup
        w_bat = 4,
        w_cue = 5,                  // probably not used as pickup
        w_knife = 6,
        w_grenade = 7,
        w_molotov = 8,
        cj_rpg_rocket = 9,          // probably not used as pickup
        w_glock = 10,
        w_eagle = 11,
        w_pumpshot = 12,
        w_shotgun = 13,
        w_uzi = 14,
        w_mp5 = 15,
        w_ak47 = 16,
        w_m4 = 17,
        w_psg1 = 18,
        w_rifle = 19,
        rpg = 20,

        // pickups
        cj_cash_pile_1 = 0x83B,     // cash pickup
        cj_first_aid_pickup = 0x84D,// health pickup
        ec_bpjacket = 0x8AF,        // body armor pickup
        cj_pigeon_05 = 0x8DC,       // flying rat
        cj_lib_pickup = 0xC56,      // happiness is...

        // episodes
        tlad_cj_seagull = 0x1AF,
        tbogt_cj_seagull = 0x574,
    }

    public enum PickupType : byte
    {
        PickupOnStreet = 2,
        PickupOnce = 3,
        PickupOnStreetSlow = 15,
        PickupMoneyNoDisappear = 19,
    }

    [SaveData]
    public partial class Pickup : SaveDataObject
    {
        public const int SizeOfPickup = 0x54;

        private int m_index;
        private int m_unknown04h;
        private int m_unknown08h;
        private int m_amount;
        private int m_unknown10h;
        private int m_unknown14h;
        private int blip;
        private uint timer;
        private Vector3 m_position;
        private int m_unknown2Ch;
        private int m_unknown30h;
        private Vector3 m_unknown34h;
        private int m_unknown40h;
        private ObjectType m_objectId;
        private short m_refNum;
        private PickupType m_pickupType;
        private byte m_flags;
        private byte m_flags2;
        private byte m_unknown4Bh;
        private int m_unknown4Ch;
        private int m_unknown50h;

        public Pickup()
        { }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            m_index = buf.ReadInt32();
            m_unknown04h = buf.ReadInt32();
            m_unknown08h = buf.ReadInt32();
            m_amount = buf.ReadInt32();
            m_unknown10h = buf.ReadInt32();
            m_unknown14h = buf.ReadInt32();
            blip = buf.ReadStruct<int>();
            timer = buf.ReadUInt32();
            m_position = buf.ReadStruct<Vector3>();
            m_unknown2Ch = buf.ReadInt32();
            m_unknown30h = buf.ReadInt32();
            m_unknown34h = buf.ReadStruct<Vector3>();
            m_unknown40h = buf.ReadInt32();
            m_objectId = buf.ReadStruct<ObjectType>();
            m_refNum = buf.ReadInt16();
            m_pickupType = buf.ReadStruct<PickupType>();
            m_flags = buf.ReadByte();
            m_flags2 = buf.ReadByte();
            m_unknown4Bh = buf.ReadByte();
            m_unknown4Ch = buf.ReadInt32();
            m_unknown50h = buf.ReadInt32();
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            buf.Write(m_index);
            buf.Write(m_unknown04h);
            buf.Write(m_unknown08h);
            buf.Write(m_amount);
            buf.Write(m_unknown10h);
            buf.Write(m_unknown14h);
            buf.Write(blip);
            buf.Write(timer);
            buf.Write(m_position);
            buf.Write(m_position.X);
            buf.Write(m_position.Y);
            buf.Write(m_position.Z);
            buf.Write(m_unknown2Ch);
            buf.Write(m_unknown30h);
            buf.Write(m_unknown34h);
            buf.Write(m_unknown40h);
            buf.Write(m_objectId);
            buf.Write(m_refNum);
            buf.Write(m_pickupType);
            buf.Write(m_flags);
            buf.Write(m_flags2);
            buf.Write(m_unknown4Bh);
            buf.Write(m_unknown4Ch);
            buf.Write(m_unknown50h);
        }

        protected override int GetSize(SerializationParams p)
        {
            return SizeOfPickup;
        }

#if DEBUG
        public override string ToString()
        {
            return $"{Index}, {PickupType}, {ObjectId}, {Amount}, {Position}";
        }
#endif
    }
}
