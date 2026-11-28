using GTASaveData.Interfaces;
using System;
using System.Diagnostics;
using System.Linq;
using System.Numerics;

namespace GTASaveData.VC
{
    [SaveData]
    public partial class PlayerPed : SaveDataObject
    {
        public const int NumWeapons = 10;
        public const int MaxModelNameLength = 22;
        public const int NumTargetableObjects = 4;
        public const int NumTargetableObjectsMobile = 26;

        private PedTypeId m_type;
        private short m_modelIndex;
        private int m_handle;
        private Vector3 m_position;
        private CharCreatedBy m_createdBy;
        private float m_health;
        private float m_armor;
        private ObservableArray<Weapon> m_weapons;
        private float m_maxStamina;
        private ObservableArray<int> m_targetableObjects;
        private int m_maxWantedLevel;
        private int m_maxChaosLevel;
        private string m_modelName;

        public PlayerPed()
            : this(0, (1 << 8) & 1)
        { }

        public PlayerPed(short model, int handle)
        {
            m_modelIndex = model;
            m_handle = handle;
            m_type = PedTypeId.Player1;
            m_createdBy = CharCreatedBy.Mission;
            m_modelName = "player";
            m_health = 100;
            m_maxStamina = 150;
            m_weapons = ArrayHelper.CreateArray<Weapon>(NumWeapons);
            m_targetableObjects = ArrayHelper.CreateArray<int>(NumTargetableObjects);
            m_position = new Vector3();
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            // PC

            // CPed
            buf.Skip(52);
            m_position = buf.ReadStruct<Vector3>();
            if (p.IsiOS) buf.Skip(283);
            else buf.Skip(288);
            m_createdBy = (CharCreatedBy) buf.ReadByte();
            if (p.IsiOS) buf.Skip(496);
            else buf.Skip(499);
            m_health = buf.ReadFloat();
            m_armor = buf.ReadFloat();
            buf.Skip(172);
            m_weapons = buf.ReadArray<Weapon>(NumWeapons);
            buf.Skip(252);

            // CPlayerPed
            buf.Skip(16);
            m_maxStamina = buf.ReadFloat();
            buf.Skip(28);
            int numTargetableObjects = (p.IsMobile) ? NumTargetableObjectsMobile : NumTargetableObjects;
            m_targetableObjects = buf.ReadArray<int>(numTargetableObjects);
            buf.Skip(164);

            Debug.Assert(buf.Offset == SizeOf<PlayerPed>(prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            // CPed
            buf.Skip(52);
            buf.Write(m_position);
            if (p.IsiOS) buf.Skip(283);
            else buf.Skip(288);
            buf.Write((byte) m_createdBy);
            if (p.IsiOS) buf.Skip(496);
            else buf.Skip(499);
            buf.Write(m_health);
            buf.Write(m_armor);
            buf.Skip(172);
            buf.Write(m_weapons, NumWeapons);
            buf.Skip(252);

            // CPlayerPed
            buf.Skip(16);
            buf.Write(m_maxStamina);
            buf.Skip(28);
            int numTargetableObjects = (p.IsMobile) ? NumTargetableObjectsMobile : NumTargetableObjects;
            buf.Write(m_targetableObjects, numTargetableObjects);
            buf.Skip(164);

            Debug.Assert(buf.Offset == SizeOf<PlayerPed>(prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            if (p.IsAndroid) return 0x730;
            if (p.IsiOS) return 0x728;
            if (p.IsPC) return 0x6D8;
            throw SizeNotDefined(prm);
        }
    }

    public enum CharCreatedBy
    {
        Unknown,
        Random,
        Mission
    }
}