using GTASaveData.Interfaces;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;

namespace GTASaveData.LCS
{
    [SaveData]
    public partial class PlayerInfo : SaveDataObject
    {
        public const int MaxPlayerNameLength = 35;

        private int m_money;
        private byte m_wastedBustedState;
        private uint m_wastedBustedTime;
        private short m_trafficMultiplier;
        private float m_roadDensity;
        private short m_carDensity;
        private int m_packagesTotal;
        private byte[] m_unknownData;
        private byte[] m_pspUnknownData;
        private byte m_unknownState;
        private byte m_unknownFlag;
        private int m_moneyOnScreen;
        private int m_packagesCollected;
        private byte m_maxHealth;
        private byte m_maxArmor;
        private bool m_infiniteSprint;
        private bool m_fastReload;
        private bool m_fireProof;
        private bool m_getOutOfJailFree;
        private bool m_getOutOfHospitalFree;
        private string m_playerName;

        public PlayerInfo()
        {
            m_playerName = "";
            m_unknownData = new byte[77];
            m_pspUnknownData = new byte[74];
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            if (param.IsMobile)
            {
                m_playerName = buf.ReadChars(MaxPlayerNameLength, unicode: true);
                buf.Skip(58);
            }
            m_money = buf.ReadInt32();
            if (param.IsPS2 || param.IsPSP)
            {
                m_wastedBustedState = buf.ReadByte();
                m_wastedBustedTime = buf.ReadUInt32();
                m_trafficMultiplier = buf.ReadInt16();
                m_roadDensity = buf.ReadFloat();
            }
            else
            {
                m_wastedBustedTime = buf.ReadUInt32();
            }
            m_moneyOnScreen = buf.ReadInt32();
            m_packagesCollected = buf.ReadInt32();
            m_packagesTotal = buf.ReadInt32();
            if (param.IsMobile)
            {
                m_roadDensity = buf.ReadFloat();
                m_trafficMultiplier = buf.ReadInt16();
                m_carDensity = buf.ReadInt16();
                m_maxHealth = buf.ReadByte();
                m_maxArmor = buf.ReadByte();
                m_wastedBustedState = buf.ReadByte();
                m_unknownState = buf.ReadByte();
                m_infiniteSprint = buf.ReadBool();
                m_fastReload = buf.ReadBool();
                m_fireProof = buf.ReadBool();
                m_getOutOfJailFree = buf.ReadBool();
                m_getOutOfHospitalFree = buf.ReadBool();
                m_unknownFlag = buf.ReadByte();
                buf.Skip(2);
            }
            else if (param.IsPSP)
            {
                m_infiniteSprint = buf.ReadBool();
                m_fastReload = buf.ReadBool();
                m_fireProof = buf.ReadBool();
                m_maxHealth = buf.ReadByte();
                m_maxArmor = buf.ReadByte();
                m_getOutOfJailFree = buf.ReadBool();
                m_getOutOfHospitalFree = buf.ReadBool();
                m_pspUnknownData = buf.ReadBytes(74);
                buf.Skip(260);
            }
            else if (param.IsPS2)
            {
                m_infiniteSprint = buf.ReadBool(4);
                m_fastReload = buf.ReadBool(4);
                m_fireProof = buf.ReadBool(4);
                m_maxHealth = buf.ReadByte();
                m_maxArmor = buf.ReadByte();
                m_getOutOfJailFree = buf.ReadBool(4);
                m_getOutOfHospitalFree = buf.ReadBool(4);
                m_unknownData = buf.ReadBytes(77);
                buf.Skip(274);
            }

            Debug.Assert(buf.Offset == SizeOf<PlayerInfo>(param));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            if (param.IsMobile)
            {
                buf.Write(m_playerName, MaxPlayerNameLength, unicode: true);
                buf.Skip(58);
            }
            buf.Write(m_money);
            if (param.IsPS2 || param.IsPSP)
            {
                buf.Write(m_wastedBustedState);
                buf.Write(m_wastedBustedTime);
                buf.Write(m_trafficMultiplier);
                buf.Write(m_roadDensity);
            }
            else
            {
                buf.Write(m_wastedBustedTime);
            }
            buf.Write(m_moneyOnScreen);
            buf.Write(m_packagesCollected);
            buf.Write(m_packagesTotal);
            if (param.IsMobile)
            {
                buf.Write(m_roadDensity);
                buf.Write(m_trafficMultiplier);
                buf.Write(m_carDensity);
                buf.Write(m_maxHealth);
                buf.Write(m_maxArmor);
                buf.Write(m_wastedBustedState);
                buf.Write(m_unknownState);
                buf.Write(m_infiniteSprint);
                buf.Write(m_fastReload);
                buf.Write(m_fireProof);
                buf.Write(m_getOutOfJailFree);
                buf.Write(m_getOutOfHospitalFree);
                buf.Write(m_unknownFlag);
                buf.Skip(2);
            }
            else if (param.IsPSP)
            {
                buf.Write(m_infiniteSprint);
                buf.Write(m_fastReload);
                buf.Write(m_fireProof);
                buf.Write(m_maxHealth);
                buf.Write(m_maxArmor);
                buf.Write(m_getOutOfJailFree);
                buf.Write(m_getOutOfHospitalFree);
                buf.Write(m_pspUnknownData);
                buf.Skip(260);
            }
            else if (param.IsPS2)
            {
                buf.Write(m_infiniteSprint, 4);
                buf.Write(m_fastReload, 4);
                buf.Write(m_fireProof, 4);
                buf.Write(m_maxHealth);
                buf.Write(m_maxArmor);
                buf.Write(m_getOutOfJailFree, 4);
                buf.Write(m_getOutOfHospitalFree, 4);
                buf.Write(m_unknownData);
                buf.Skip(274);
            }

            Debug.Assert(buf.Offset == SizeOf<PlayerInfo>(param));
        }

        protected override int GetSize(SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            if (param.IsPSP) return 0x170;
            if (param.IsPS2) return 0x190;
            if (param.IsMobile) return 0xA8;
            throw SizeNotDefined(param);
        }
    }

    public enum PlayerOutfit
    {
        [Description("Casual")]
        Casual,

        [Description("Leone's Suit")]
        Leone,

        [Description("Overalls")]
        Overalls,

        [Description("Avenging Angels")]
        AvengingAngels,

        [Description("Chauffeur")]
        Chauffer,

        [Description("Lawyer")]
        Lawyer,

        [Description("Tuxedo")]
        Tuxedo,

        [Description("'The King' Jumpsuit")]
        TheKing,

        [Description("Cox Mascot Suit")]
        Cox,

        [Description("Underwear")]
        Underwear,

        [Description("Hero Garb")]
        Hero,

        [Description("'Dragon' Jumpsuit")]
        Dragon,

        [Description("Antonio")]
        Antonio,

        [Description("Sweats")]
        Sweats,

        [Description("Goodfella")]
        Goodfella,

        [Description("Wiseguy")]
        Wiseguy,
    }

    [Flags]
    public enum PlayerOutfitFlags : ushort
    {
        None,
        Casual = (1 << 0),
        Leone = (1 << 1),
        Overalls = (1 << 2),
        AvengingAngels = (1 << 3),
        Chauffer = (1 << 4),
        Lawyer = (1 << 5),
        Tuxedo = (1 << 6),
        TheKing = (1 << 7),
        Cox = (1 << 8),
        Underwear = (1 << 9),
        Hero = (1 << 10),
        Dragon = (1 << 11),
        Antonio = (1 << 12),
        Sweats = (1 << 13),
        Goodfella = (1 << 14),
        Wiseguy = (1 << 15),
    }
}
