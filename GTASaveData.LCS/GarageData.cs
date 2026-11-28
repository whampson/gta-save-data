using GTASaveData.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;

#pragma warning disable CS0618 // Type or member is obsolete
namespace GTASaveData.LCS
{
    [JsonObject]
    [SaveData]
    public partial class GarageData : SaveDataObject,
        IEnumerable<Garage>
    {
        public const int NumStoredCars = 48;
        public const int MaxNumGarages = 32;

        private int m_numGarages;

        [SaveDataPropertyName("FreeBombs")]
        private bool m_bombsAreFree;

        [SaveDataPropertyName("FreeResprays")]
        private bool m_respraysAreFree;

        [Obsolete("Not used by the game.")]
        private int m_carsCollected;        // not used

        [Obsolete("Not used by the game.")]
        private int m_bankVansCollected;    // not used

        [Obsolete("Not used by the game.")]
        private int m_policeCarsCollected;  // not used

        private LoveMediaCars m_carTypesCollected;

        [Obsolete("Not used by the game.")]
        private int m_carTypesCollected2;   // not used

        [Obsolete("Not used by the game.")]
        private int m_carTypesCollected3;   // not used

        [Obsolete("Not used by the game.")]
        private int m_carTypesCollected4;   // not used

        [SaveDataPropertyName("TimeHelpMessageLastShown")]
        private uint m_lastTimeHelpMessage;

        private ObservableArray<StoredCar> m_carsInSafeHouse;
        private ObservableArray<Garage> m_garages;

        public Garage this[int i]
        {
            get { return Garages[i]; }
            set { Garages[i] = value; OnPropertyChanged(); }
        }

        public IEnumerable<StoredCar> StoredCarsPortland
        {
            get
            {
                for (int i = 0; i < NumStoredCars; i++)
                {
                    if ((i % 12) == 0) yield return CarsInSafeHouse[i];
                }
            }
        }

        public IEnumerable<StoredCar> StoredCarsStaunton
        {
            get
            {
                for (int i = 0; i < NumStoredCars; i++)
                {
                    if ((i % 12) == 1) yield return CarsInSafeHouse[i];
                }
            }
        }

        public IEnumerable<StoredCar> StoredCarsShoreside
        {
            get
            {
                for (int i = 0; i < NumStoredCars; i++)
                {
                    if ((i % 12) == 2) yield return CarsInSafeHouse[i];
                }
            }
        }

        public GarageData()
        {
            m_carsInSafeHouse = ArrayHelper.CreateArray<StoredCar>(NumStoredCars);
            m_garages = ArrayHelper.CreateArray<Garage>(MaxNumGarages);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            m_numGarages = buf.ReadInt32();
            m_bombsAreFree = buf.ReadBool(4);
            m_respraysAreFree = buf.ReadBool(4);
            m_carsCollected = buf.ReadInt32();
            m_bankVansCollected = buf.ReadInt32();
            m_policeCarsCollected = buf.ReadInt32();
            m_carTypesCollected = (LoveMediaCars) buf.ReadInt32();
            m_carTypesCollected2 = buf.ReadInt32();
            m_carTypesCollected3 = buf.ReadInt32();
            m_carTypesCollected4 = buf.ReadInt32();
            m_lastTimeHelpMessage = buf.ReadUInt32();
            m_carsInSafeHouse = buf.ReadArray<StoredCar>(NumStoredCars);
            m_garages = buf.ReadArray<Garage>(MaxNumGarages);
            buf.Skip(344);

            Debug.Assert(buf.Offset == SizeOf<GarageData>(param));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            buf.Write(m_numGarages);
            buf.Write(m_bombsAreFree, 4);
            buf.Write(m_respraysAreFree, 4);
            buf.Write(m_carsCollected);
            buf.Write(m_bankVansCollected);
            buf.Write(m_policeCarsCollected);
            buf.Write((int) m_carTypesCollected);
            buf.Write(m_carTypesCollected2);
            buf.Write(m_carTypesCollected3);
            buf.Write(m_carTypesCollected4);
            buf.Write(m_lastTimeHelpMessage);
            buf.Write(m_carsInSafeHouse, NumStoredCars);
            buf.Write(m_garages, MaxNumGarages);

            // Game writes some garbage here due to incorrect size calculation
            buf.Skip(344);

            Debug.Assert(buf.Offset == SizeOf<GarageData>(param));
        }

        protected override int GetSize(SerializationParams p)
        {
            LCSSaveParams param = p as LCSSaveParams;

            if (param.IsPS2) return 0x29C4;
            if (param.IsPSP || param.IsMobile) return 0x25C4;
            throw SizeNotDefined(param);
        }

        public IEnumerator<Garage> GetEnumerator()
        {
            return Garages.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    [Flags]
    public enum LoveMediaCars : int
    {
        [Description("Hearse")]
        Hearse = 1 << 0,

        [Description("Faggio")]
        Faggio = 1 << 1,

        [Description("Freeway")]
        Freeway = 1 << 2,

        [Description("Deimos SP")]
        DeimosSP = 1 << 3,

        [Description("Manana")]
        Manana = 1 << 4,

        [Description("Hellenbach GT")]
        HellenbachGT = 1 << 5,

        [Description("Phobos VT")]
        PhobosVT = 1 << 6,

        [Description("V8 Ghost")]
        V8Ghost = 1 << 7,

        [Description("Thunder Rodd")]
        ThunderRodd = 1 << 8,

        [Description("PCJ-600")]
        PCJ600 = 1 << 9,

        [Description("Sentinel")]
        Sentinel = 1 << 10,

        [Description("Infernus")]
        Infernus = 1 << 11,

        [Description("Banshee")]
        Banshee = 1 << 12,

        [Description("Patriot")]
        Patriot = 1 << 13,

        [Description("BF Injection")]
        BFInjection = 1 << 14,

        [Description("Landstalker")]
        Landstalker = 1 << 15,
    }
}
#pragma warning restore CS0618 // Type or member is obsolete
