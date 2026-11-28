using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;

namespace GTASaveData.GTA3
{
    /// <summary>
    /// The data block in GTA3 save files that stores garage information,
    /// including vehicles stored by the player.
    /// </summary>
    [SaveData]
    public partial class GarageBlock : SaveDataObject
    {
        public const int NumGarageStoredCars = 6;
        public const int NumSafeHouses = 3;
        public const int NumStoredCars = NumSafeHouses * NumGarageStoredCars;

        private const int JunkSize = 244;
        private const int JunkSizeDE = 756;

        /// <summary>
        /// The number of slots used in the <see cref="Garages"/> array.
        /// </summary>
        private int m_numGarages;

        /// <summary>
        /// When set, bombs fitted to the player's vehicle at 8-Ball's Bomb Shop incur zero cost.
        /// </summary>
        [SaveDataPropertyName("FreeBombs")]
        private bool m_bombsAreFree;

        /// <summary>
        /// When set, Pay'n'Spray visits incur zero cost.
        /// </summary>
        [SaveDataPropertyName("FreeResprays")]
        private bool m_respraysAreFree;

        /// <summary>
        /// Unused variable meant to keep track of cars collected.
        /// Leftover from early implementation of Import/Export garages?
        /// </summary>
        /// <remarks>
        /// This field is totally useless; it is not used at all by the game.
        /// </remarks>
        private int m_carsCollected;

        /// <summary>
        /// The number of Securicars collected.
        /// </summary>
        /// <remarks>
        /// This value is only incremented when the <see cref="Garage.Type"/> is
        /// <see cref="GarageType.CollectSpecificCars"/> and the <see cref="Garage.TargetModelIndex"/>
        /// is 118 (<c>MI_SECURICA</c>).
        /// </remarks>
        private int m_bankVansCollected;

        /// <summary>
        /// The number of Police cars collected.
        /// </summary>
        /// <remarks>
        /// This value is only incremented when the <see cref="Garage.Type"/> is
        /// <see cref="GarageType.CollectSpecificCars"/> and the <see cref="Garage.TargetModelIndex"/>
        /// is 116 (<c>MI_POLICE</c>).
        /// <para>
        /// There is no garage in the vanilla game set up to collect Police cars, but
        /// the functionality is still there, so it's possible to create one.
        /// </para>
        /// </remarks>
        private int m_policeCarsCollected;

        /// <summary>
        /// Collected car mask for <see cref="GarageType.CollectCars1"/>.
        /// </summary>
        /// <remarks>
        /// This is the list of cars collected for the Portland Import/Export
        /// garage in the vanilla game.
        /// </remarks>
        private CollectCars1Types m_carTypesCollected1;

        /// <summary>
        /// Collected car mask for <see cref="GarageType.CollectCars2"/>.
        /// </summary>
        /// <remarks>
        /// This is the list of cars collected for the Shoreside Vale Import/Export
        /// garage in the vanilla game.
        /// </remarks>
        private CollectCars2Types m_carTypesCollected2;

        /// <summary>
        /// Collected car mask for <see cref="GarageType.CollectCars3"/>.
        /// </summary>
        /// <remarks>
        /// This garage type is not used in the vanilla game, but it still functions... sort of.
        /// Interestingly, all 16 vehicles needed are Landstalkers, but only one of them can be
        /// "collected" due to how the game's collection logic works.
        /// </remarks>
        private CollectCar3Types m_carTypesCollected3;

        /// <summary>
        /// The last time the <c>GA_21</c> message was shown.
        /// </summary>
        /// <remarks>
        /// <c>GA_21</c>: <i>You cannot store any more cars in this garage.</i>
        /// </remarks>
        private uint m_lastTimeHelpMessage;

        /// <summary>
        /// The list of cars stored in safehouse garages by the player.
        /// </summary>
        /// <remarks>
        /// The cars in this list are interpolated based on the safehouse
        /// at which they're stored; <c>CarsInSafeHouse[0]</c> is car 0 for
        /// the Portland safehouse, <c>CarsInSafeHouse[1]</c> is car 0 for
        /// the Staunton Island safehouse, <c>CarsInSafeHouse[2]</c> is car
        /// 0 for the Shoreside Vale safehouse, and so on. Use
        /// <see cref="CarsInSafeHouse1"/>, <see cref="CarsInSafeHouse2"/>,
        /// and <see cref="CarsInSafeHouse3"/> to get a list of stored cars
        /// for each safehouse.
        /// </remarks>
        private ObservableArray<StoredCar> m_carsInSafeHouse;

        /// <summary>
        /// The list of garages in use by the game script.
        /// </summary>
        /// <remarks>
        /// The number of slots in use is controlled by <see cref="NumGarages"/>. The
        /// total size of the array is controlled by  <see cref="GTA3SaveParams.NumGarages"/>.
        /// </remarks>
        private ObservableArray<Garage> m_garages;

        /// <summary>
        /// The list of cars stored in <see cref="GarageType.Hideout1"/>
        /// (Portland safehouse).
        /// </summary>
        public IEnumerable<StoredCar> CarsInSafeHouse1
        {
            get
            {
                for (int i = 0; i < NumStoredCars; i++)
                {
                    if ((i % NumSafeHouses) == 0)
                    {
                        yield return CarsInSafeHouse[i];
                    }
                }
            }
        }

        /// <summary>
        /// The list of cars stored in <see cref="GarageType.Hideout2"/>
        /// (Staunton Island safehouse).
        /// </summary>
        public IEnumerable<StoredCar> CarsInSafeHouse2
        {
            get
            {
                for (int i = 0; i < NumStoredCars; i++)
                {
                    if ((i % NumSafeHouses) == 1)
                    {
                        yield return CarsInSafeHouse[i];
                    }
                }
            }
        }

        /// <summary>
        /// The list of cars stored in <see cref="GarageType.Hideout3"/>
        /// (Shoreside Vale safehouse).
        /// </summary>
        public IEnumerable<StoredCar> CarsInSafeHouse3
        {
            get
            {
                for (int i = 0; i < NumStoredCars; i++)
                {
                    if ((i % NumSafeHouses) == 2)
                    {
                        yield return CarsInSafeHouse[i];
                    }
                }
            }
        }

        public GarageBlock()
        {
            m_carsInSafeHouse = ArrayHelper.CreateArray<StoredCar>(NumStoredCars);
            m_garages = new ObservableArray<Garage>();
        }

        /// <summary>
        /// Returns the next free slot in the <see cref="Garages"/> array, or <c>null</c>if no slots are free.
        /// </summary>
        public Garage FindNextFreeSlot()
        {
            return Garages.FirstOrDefault(g => !g.IsUsed());
        }

        /// <summary>
        /// Returns the first garage of the specified type, or <c>null</c> if none exist.
        /// </summary>
        public Garage FindGarageType(GarageType type)
        {
            return Garages.FirstOrDefault(g => g.Type == type);
        }

        /// <summary>
        /// Returns the garage that intersects the specified point, or <c>null</c> if none exist.
        /// </summary>
        public Garage FindGarageAt(Vector3 point)
        {
            foreach (var g in Garages)
            {
                if (g.IsPointWithinGarage(point))
                {
                    return g;
                }
            }

            return null;
        }

        /// <summary>
        /// Returns the garage of a specified type that intersects the specified point, or <c>null</c> if none exist.
        /// </summary>
        public Garage FindGarageTypeAt(GarageType type, Vector3 point)
        {
            foreach (var g in Garages.Where(x => x.Type == type))
            {
                if (g.IsPointWithinGarage(point))
                {
                    return g;
                }
            }

            return null;
        }

        /// <summary>
        /// Returns a list of garages that intersect the specified sphere, or <c>null</c> if none exist.
        /// </summary>
        public IEnumerable<Garage> FindGaragesNear(Vector3 point, float radius)
        {
            var nearest = new List<Garage>();
            foreach (var g in Garages)
            {
                if (g.IsGarageWithinSphere(point, radius))
                {
                    nearest.Add(g);
                }
            }

            return nearest;
        }

        /// <summary>
        /// Returns a list of garages of the specified type that intersect the specified sphere, or <c>null</c> if none exist.
        /// </summary>
        public IEnumerable<Garage> FindGarageTypesNear(GarageType type, Vector3 point, float radius)
        {
            var nearest = new List<Garage>();
            foreach (var g in Garages.Where(x => x.Type == type))
            {
                if (g.IsGarageWithinSphere(point, radius))
                {
                    nearest.Add(g);
                }
            }

            return nearest;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            m_numGarages = buf.ReadInt32();
            m_bombsAreFree = buf.ReadBool(4);
            m_respraysAreFree = buf.ReadBool(4);
            m_carsCollected = buf.ReadInt32();
            m_bankVansCollected = buf.ReadInt32();
            m_policeCarsCollected = buf.ReadInt32();
            m_carTypesCollected1 = (CollectCars1Types) buf.ReadInt32();
            m_carTypesCollected2 = (CollectCars2Types) buf.ReadInt32();
            m_carTypesCollected3 = (CollectCar3Types) buf.ReadInt32();
            m_lastTimeHelpMessage = buf.ReadUInt32();
            m_carsInSafeHouse = buf.ReadArray<StoredCar>(NumStoredCars);
            m_garages = buf.ReadArray<Garage>(p.NumGarages);

            // Game writes some garbage here due to incorrect size calculation
            buf.Skip((p.IsDE) ? JunkSizeDE : JunkSize);

            Debug.Assert(buf.Offset == SizeOf<GarageBlock>(prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            buf.Write(m_numGarages);
            buf.Write(m_bombsAreFree, 4);
            buf.Write(m_respraysAreFree, 4);
            buf.Write(m_carsCollected);
            buf.Write(m_bankVansCollected);
            buf.Write(m_policeCarsCollected);
            buf.Write((int) m_carTypesCollected1);
            buf.Write((int) m_carTypesCollected2);
            buf.Write((int) m_carTypesCollected3);
            buf.Write(m_lastTimeHelpMessage);
            buf.Write(m_carsInSafeHouse, NumStoredCars);
            buf.Write(m_garages, p.NumGarages);

            // Game writes some garbage here due to incorrect size calculation
            buf.Skip((p.IsDE) ? JunkSizeDE : JunkSize);

            Debug.Assert(buf.Offset == SizeOf<GarageBlock>(prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            return sizeof(int)
                + 2 * sizeof(int)
                + 3 * sizeof(int)
                + 3 * sizeof(int)
                + sizeof(int)
                + SizeOf<StoredCar>(prm) * NumStoredCars
                + SizeOf<Garage>(prm) * p.NumGarages
                + ((p.IsDE) ? JunkSizeDE : JunkSize);
        }
    }
}
