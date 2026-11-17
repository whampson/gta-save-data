using GTASaveData.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace GTASaveData.VC
{
    [SaveData]
    public partial class PedPool : SaveDataObject,
        IEnumerable<PlayerPed>
    {
        // Yes, you can have multiple player peds
        // You get some weird behavior though...

        private ObservableArray<PlayerPed> m_playerPeds;

        public ObservableArray<PlayerPed> PlayerPeds
        {
            get { return m_playerPeds; }
            set { m_playerPeds = value; OnPropertyChanged(); }
        }

        public PlayerPed this[int i]
        {
            get { return PlayerPeds[i]; }
            set { PlayerPeds[i] = value; OnPropertyChanged(); }
        }

        public int NumPlayerPeds
        {
            get { return PlayerPeds.Count; }
        }

        public PedPool()
        {
            PlayerPeds = new ObservableArray<PlayerPed>()
            {
                new PlayerPed()
            };
        }

        public PlayerPed GetPlayerPed()
        {
            if (PlayerPeds.Count == 0)
            {
                throw new InvalidOperationException(Strings.Error_InvalidOperation_PedPoolNoPlayerPed);
            }

            return PlayerPeds[0];
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            var param = (VCSaveParams) prm;

            PlayerPeds.Clear();

            int numPeds = buf.ReadInt32();
            for (int i = 0; i < numPeds; i++)
            {
                PedTypeId type = (PedTypeId) buf.ReadInt32();
                short model = buf.ReadInt16();
                int handle = buf.ReadInt32();
                PlayerPed p = new PlayerPed(model, handle) { Type = type };
                Serializer.Read(p, buf, prm);
                p.MaxWantedLevel = buf.ReadInt32();
                p.MaxChaosLevel = buf.ReadInt32();
                p.ModelName = buf.ReadChars(PlayerPed.MaxModelNameLength);
                if (param.IsMobile) buf.Skip(4);
                PlayerPeds.Add(p);
            }

            Debug.Assert(buf.Offset == SizeOf(this, prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            var param = (VCSaveParams) prm;

            buf.Write(PlayerPeds.Count);

            foreach (PlayerPed p in PlayerPeds)
            {
                buf.Write((int) p.Type);
                buf.Write(p.ModelIndex);
                buf.Write(p.Handle);
                buf.Write(p);
                buf.Write(p.MaxWantedLevel);
                buf.Write(p.MaxChaosLevel);
                buf.Write(p.ModelName, PlayerPed.MaxModelNameLength);
                if (param.IsMobile) buf.Skip(4);
            }

            Debug.Assert(buf.Offset == SizeOf(this, prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            var param = (VCSaveParams) prm;

            int headerSize = 2 * sizeof(int) + sizeof(short);
            int footerSize = 2 * sizeof(int) + PlayerPed.MaxModelNameLength;
            if (param.IsMobile) footerSize += sizeof(int);

            int size = 0;
            foreach (PlayerPed p in PlayerPeds)
            {
                size += headerSize;
                size += SizeOf(p, prm);
                size += footerSize;
            }

            return sizeof(int) + size;
        }

        public IEnumerator<PlayerPed> GetEnumerator()
        {
            return PlayerPeds.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}