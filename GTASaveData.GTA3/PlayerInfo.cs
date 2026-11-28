using System;
using System.Diagnostics;

namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class PlayerInfo : SaveDataObject
    {
        public const int MaxPlayerNameLength = 70;

        private int m_money;
        private WastedBustedState m_wastedBustedState;
        private uint m_wastedBustedTime;
        private short m_trafficMultiplier;
        private float m_roadDensity;
        private int m_moneyOnScreen;
        private int m_packagesCollected;
        private int m_packagesTotal;
        private bool m_infiniteSprint;
        private bool m_fastReload;
        private bool m_getOutOfJailFree;
        private bool m_getOutOfHospitalFree;
        private string m_playerName;

        public PlayerInfo()
        {
            m_playerName = "";
        }

        public int GiveMoney(int amount, bool animate = false)
        {
            Money += amount;
            if (!animate) MoneyOnScreen = Money;

            return Money;
        }

        public void SetMoney(int amount)
        {
            Money = amount;
            MoneyOnScreen = amount;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            m_money = buf.ReadInt32();
            m_wastedBustedState = (WastedBustedState) buf.ReadByte();
            m_wastedBustedTime = buf.ReadUInt32();
            m_trafficMultiplier = buf.ReadInt16();
            m_roadDensity = buf.ReadFloat();
            m_moneyOnScreen = buf.ReadInt32();
            m_packagesCollected = buf.ReadInt32();
            m_packagesTotal = buf.ReadInt32();
            m_infiniteSprint = buf.ReadBool();
            m_fastReload = buf.ReadBool();
            m_getOutOfJailFree = buf.ReadBool();
            m_getOutOfHospitalFree = buf.ReadBool();
            m_playerName = buf.ReadChars(MaxPlayerNameLength);

            if (p.IsPS2) buf.Skip(175);
            else buf.Skip(215);

            Debug.Assert(buf.Offset == SizeOf<PlayerInfo>(prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            buf.Write(m_money);
            buf.Write((byte) m_wastedBustedState);
            buf.Write(m_wastedBustedTime);
            buf.Write(m_trafficMultiplier);
            buf.Write(m_roadDensity);
            buf.Write(m_moneyOnScreen);
            buf.Write(m_packagesCollected);
            buf.Write(m_packagesTotal);
            buf.Write(m_infiniteSprint);
            buf.Write(m_fastReload);
            buf.Write(m_getOutOfJailFree);
            buf.Write(m_getOutOfHospitalFree);
            buf.Write(m_playerName, MaxPlayerNameLength);

            // Game writes some garbage here due to incorrect size calculation
            if (p.IsPS2) buf.Skip(175);
            else buf.Skip(215);

            Debug.Assert(buf.Offset == SizeOf<PlayerInfo>(prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            if (p.IsPS2) return 0x114;
            return 0x13C;
        }
    }

    public enum WastedBustedState
    {
        Playing,
        Wasted,
        Busted,
        FailedCriticalMission
    }
}
