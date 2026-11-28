using GTASaveData.Interfaces;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Numerics;

namespace GTASaveData.LCS
{
    [SaveData]
    public partial class StoredCar : SaveDataObject
    {
        private int m_model;
        private Vector3 m_position;
        private Vector3 m_forward;
        private float m_tractionMultiplier;
        private StoredCarFlags m_flags;
        private byte m_color1;
        private byte m_color2;
        private RadioStation m_radio;
        private sbyte m_extra1;
        private sbyte m_extra2;

        public StoredCar()
        {
            m_position = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            m_model = buf.ReadInt32();
            m_position = buf.ReadStruct<Vector3>();
            m_forward = buf.ReadStruct<Vector3>();
            m_tractionMultiplier = buf.ReadFloat();
            m_flags = (StoredCarFlags) buf.ReadInt32();
            m_color1 = buf.ReadByte();
            m_color2 = buf.ReadByte();
            m_radio = (RadioStation) buf.ReadSByte();
            m_extra1 = buf.ReadSByte();
            m_extra2 = buf.ReadSByte();
            buf.Skip(3);

            Debug.Assert(buf.Offset == SizeOf<StoredCar>());
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            buf.Write(m_model);
            buf.Write(m_position);
            buf.Write(m_forward);
            buf.Write(m_tractionMultiplier);
            buf.Write((int) m_flags);
            buf.Write(m_color1);
            buf.Write(m_color2);
            buf.Write((sbyte) m_radio);
            buf.Write(m_extra1);
            buf.Write(m_extra2);
            buf.Skip(3);

            Debug.Assert(buf.Offset == SizeOf<StoredCar>());
        }

        protected override int GetSize(SerializationParams p)
        {
            return 0x2C;
        }
    }

    [Flags]
    public enum StoredCarFlags
    {
        [Description("Bullet Proof")]
        BulletProof     = 0b_00000000_00000001,     // Won't take bullet damage

        [Description("Fire Proof")]
        FireProof       = 0b_00000000_00000010,     // Won't take fire damage

        [Description("Explosion Proof")]
        ExplosionProof  = 0b_00000000_00000100,     // Won't take explosion damage

        [Description("Collision Proof")]
        CollisionProof  = 0b_00000000_00001000,     // Won't take collision damage

        [Description("Melee Proof (broken)")]
        MeleeProof      = 0b_00000000_00010000,     // Won't take melee damage (doesn't work)

        [Description("Pop Proof")]
        PopProof        = 0b_00000000_00100000,     // Tires won't pop

        [Description("Strong")]
        Strong          = 0b_00000000_01000000,     // Car can take about 4x more collision damage

        [Description("Heavy")]
        Heavy           = 0b_00000000_10000000,     // Car has higher mass

        [Description("Permanent Color")]
        PermanentColor  = 0b_00000001_00000000,     // Can't be painted a different color

        [Description("Time Bomb")]
        TimeBomb        = 0b_00000010_00000000,     // Fitted with a time bomb

        [Description("Tip Proof")]
        TipProof        = 0b_00000100_00000000,     // Won't explode if tipped over

        [Description("Marked")]
        Marked          = 0b_10000000_00000000,     // Marked for mission; game won't delete if left stranded
    }

    public enum BombType
    {
        [Description("(none)")]
        None,

        [Description("Timer")]
        Timer,

        [Description("Ignition")]
        Ignition,

        [Description("Remote")]
        Remote,

        [Description("Timer (armed)")]
        TimerArmed,

        [Description("Ignition (armed)")]
        IgnitionArmed
    }

    public enum RadioStation
    {
        [Description("Head Radio")]
        HeadRadio,

        [Description("Double Clef FM")]
        DoubleClefFM,

        [Description("K-Jah")]
        KJah,

        [Description("Rise FM")]
        RiseFM,

        [Description("Lips 106")]
        Lips106,

        [Description("Radio Del Mundo")]
        RadioDelMundo,

        [Description("MSX 98")]
        Msx98,

        [Description("Flashback FM")]
        FlashbackFM,

        [Description("The Liberty Jam")]
        TheLibertyJam,

        [Description("LCFR")]
        LCFR,

        [Description("Mix Tape")]
        MixTape,

        [Description("(radio off)")]
        None
    }
}
