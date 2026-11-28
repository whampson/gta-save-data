using System;
using System.Diagnostics;
using System.Linq;
using System.Numerics;

namespace GTASaveData.GTA3
{
    /// <summary>
    /// A saved player ped.
    /// </summary>
    /// <remarks>
    /// This is the saved version of the <c>CPlayerPed</c> class from the game.
    /// In the save file, the entirety of the <c>CPlayerPed</c> object is saved,
    /// but only a handful of fields are restored upon load. This class contains
    /// only those fields.
    /// </remarks>
    [SaveData]
    public partial class PlayerPed : SaveDataObject
    {
        /// <summary>
        /// The number of elements in the weapon array.
        /// </summary>
        public const int NumWeapons = 13;

        /// <summary>
        /// The maximum length of the model name including the NULL terminator.
        /// </summary>
        public const int ModelNameLength = 24;

        /// <summary>
        /// The number of elements in the targetable objects array.
        /// </summary>
        public const int NumTargetableObjects = 4;

        /// <summary>
        /// The ped type.
        /// </summary>
        /// <remarks>
        /// Should almost always be <see cref="PedTypeId.Player1"/>.
        /// Game may crash otherwise.
        /// </remarks>
        private PedTypeId m_type;

        /// <summary>
        /// The player model index.
        /// </summary>
        /// <remarks>
        /// Should almost always be 0 (<c>MI_PLAYER</c>).
        /// </remarks>
        private short m_modelIndex;

        /// <summary>
        /// The ped pool handle.
        /// </summary>
        /// <remarks>
        /// This is effectively the index in the pool of this player ped
        /// plus some flags. This value is largely irrelevent, but it should
        /// be unique and not too large. It's computed as follows:
        /// <code>handle = (index &lt;&lt; 8) | flags</code>
        /// </remarks>
        private int m_handle;

        /// <summary>
        /// The coordinates of this player in the game world.
        /// </summary>
        private Vector3 m_position;

        /// <summary>
        /// Used to distinguish between characters created for missions vs.
        /// random peds.
        /// </summary>
        /// <remarks>
        /// Should be <see cref="CharCreatedBy.Mission"/> for player peds, but
        /// I don't think changing it has any real effect for player peds.
        /// </remarks>
        [SaveDataPropertyName("CharCreatedBy")]
        private CharCreatedBy m_createdBy;

        /// <summary>
        /// The player ped's current health.
        /// </summary>
        private float m_health;

        /// <summary>
        /// The player ped's current armor.
        /// </summary>
        private float m_armor;

        /// <summary>
        /// The player ped's weapon inventory.
        /// </summary>
        /// <seealso cref="GiveWeapon(WeaponType, int)"/>
        /// <seealso cref="GetWeapon(WeaponType)"/>
        /// <seealso cref="SetWeapon(WeaponType, Weapon)"/>
        private ObservableArray<Weapon> m_weapons;

        /// <summary>
        /// This value is useless pretty much useless. It's not really
        /// used for anything in-game.
        /// </summary>
        private byte m_maxWeaponTypeAllowed;

        /// <summary>
        /// The player ped's maximum sprint energy. In a normal game, this
        /// ranges from 150 to 1000.
        /// </summary>
        private float m_maxStamina;

        /// <summary>
        /// List of targetable objects. Each entry is an object handle.
        /// A max of 4 entries is allowed.
        /// </summary>
        /// <remarks>
        /// Entires are added to this list by opcode 035D (<c>MAKE_OBJECT_TARGETTABLE</c>).
        /// This is only used in a few places in the vanilla script, namely for the targets
        /// behind AmmuNation in Portland, the evidence pieces in <i>Evidence Dash</i>, and the
        /// full-body cast in <i>Plaster Blaster</i>.
        /// </remarks>
        private ObservableArray<int> m_targetableObjects;

        /// <summary>
        /// The maximum wanted level. Valid values: 0-6
        /// </summary>
        /// <seealso cref="SetMaximumWantedLevel(int)"/>
        private int m_maxWantedLevel;

        /// <summary>
        /// The maximum number of chaos points that can be attained.
        /// </summary>
        /// <remarks>
        /// Chaos points are responsible for determining the current
        /// wanted level. Each crime committed adds to the chaos points.
        /// Over time, chaos decreases if the player is out of sight of
        /// the cops and does not commit any crimes. Use
        /// <see cref="SetMaximumWantedLevel(int)"/> to set the maximum
        /// chaos to the default value for a given wanted level.
        /// </remarks>
        /// <seealso cref="SetMaximumWantedLevel(int)"/>
        [SaveDataPropertyName("MaxChaos")]
        private int m_maxChaosLevel;

        /// <summary>
        /// The name of the ped model to use for this player ped.
        /// </summary>
        /// <remarks>
        /// Only 'Special' models are allowed. See
        /// <see href="https://gtamods.com/wiki/023C#List_of_valid_models"/>.
        /// <para>
        /// NOTE: starting a mission with any model other than "player"
        /// will crash the game when the cutscene loads!
        /// </para>
        /// </remarks>
        private string m_modelName;

        public PlayerPed()
        {
            m_modelName = "player";
            m_weapons = ArrayHelper.CreateArray<Weapon>(NumWeapons);
            m_targetableObjects = ArrayHelper.CreateArray<int>(NumTargetableObjects);
        }

        /// <summary>
        /// Gives the player the specified amount of ammo for a given
        /// weapon slot.
        /// </summary>
        /// <returns>The <see cref="Weapon"/> object for the given slot.</returns>
        public Weapon GiveWeapon(WeaponType slot, int ammo)
        {
            Weapon w = Weapons[(int) slot];
            w.AmmoTotal += ammo;

            // Fix weapon type and state
            if (w.Type != slot)
            {
                w.Type = slot;
            }
            if (w.State != WeaponState.Ready)
            {
                w.State = WeaponState.Ready;
            }

            return w;
        }

        /// <summary>
        /// Gets the <see cref="Weapon"/> object for a given weapon slot.
        /// </summary>
        public Weapon GetWeapon(WeaponType slot)
        {
            return Weapons[(int) slot];
        }

        /// <summary>
        /// Sets the <see cref="Weapon"/> object for a given weapon slot.
        /// </summary>
        public void SetWeapon(WeaponType slot, Weapon w)
        {
            if (w.Type != slot)
            {
                w.Type = slot;
            }
            Weapons[(int) slot] = w;
        }

        /// <summary>
        /// Clears all weapon slots.
        /// </summary>
        public void ClearWeapons()
        {
            for (int i = 0; i < NumWeapons; i++)
            {
                Weapon w = GetWeapon((WeaponType) i);
                w.Type = (WeaponType) i;
                w.State = WeaponState.Ready;
                w.AmmoInClip = 0;
                w.AmmoTotal = 0;
                w.Timer = 0;
                w.AddRotOffset = false;
            }
        }

        /// <summary>
        /// Sets the maximum wanted level and maximum chaos. Valid values: 0-6.
        /// </summary>
        /// <remarks>
        /// The maximum chaos will be set to the game's default value for each
        /// wanted level.
        /// </remarks>
        public void SetMaximumWantedLevel(int level)
        {
            switch (level)
            {
                case 0:
                    MaxChaos = 0;
                    MaxWantedLevel = 0;
                    break;
                case 1:
                    MaxChaos = 120;
                    MaxWantedLevel = 1;
                    break;
                case 2:
                    MaxChaos = 300;
                    MaxWantedLevel = 2;
                    break;
                case 3:
                    MaxChaos = 600;
                    MaxWantedLevel = 3;
                    break;
                case 4:
                    MaxChaos = 1200;
                    MaxWantedLevel = 4;
                    break;
                case 5:
                    MaxChaos = 2400;
                    MaxWantedLevel = 5;
                    break;
                case 6:
                    MaxChaos = 4800;
                    MaxWantedLevel = 6;
                    break;
            }
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            if (!p.IsPS2) buf.Skip(4);
            buf.Skip(48);
            m_position = buf.ReadStruct<Vector3>();
            if (p.IsPC || p.IsXbox) buf.Skip(288);
            if (p.IsiOS) buf.Skip(292);
            if (p.IsAndroid || p.IsDE) buf.Skip(296);     // TODO: need to delineate between IsPC and IsDE
            if (p.IsPS2JP) buf.Skip(324);
            else if (p.IsPS2) buf.Skip(356);
            m_createdBy = (CharCreatedBy) buf.ReadByte();
            buf.Skip(351);
            if (p.IsXbox) buf.Skip(4);
            m_health = buf.ReadFloat();
            m_armor = buf.ReadFloat();
            if (p.IsPS2) buf.Skip(164);
            else buf.Skip(148);
            m_weapons = buf.ReadArray<Weapon>(NumWeapons);
            buf.Skip(5);
            m_maxWeaponTypeAllowed = buf.ReadByte();
            buf.Skip(178);
            if (p.IsMobile || p.IsDE) buf.Skip(4);
            if (p.IsPS2) buf.Skip(8);
            m_maxStamina = buf.ReadFloat();
            buf.Skip(28);
            m_targetableObjects = buf.ReadArray<int>(NumTargetableObjects);
            if (p.IsPC || p.IsXbox) buf.Skip(116);
            if (p.IsMobile || p.IsDE) buf.Skip(144);
            if (p.IsPS2) buf.Skip(16);

            Debug.Assert(buf.Offset == SizeOf<PlayerPed>(prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            if (!p.IsPS2) buf.Skip(4);
            buf.Skip(48);
            buf.Write(m_position);
            if (p.IsPC || p.IsXbox) buf.Skip(288);
            if (p.IsiOS) buf.Skip(292);
            if (p.IsAndroid || p.IsDE) buf.Skip(296);
            if (p.IsPS2JP) buf.Skip(324);
            else if (p.IsPS2) buf.Skip(356);
            buf.Write((byte) m_createdBy);
            buf.Skip(351);
            if (p.IsXbox) buf.Skip(4);
            buf.Write(m_health);
            buf.Write(m_armor);
            if (p.IsPS2) buf.Skip(164);
            else buf.Skip(148);
            buf.Write(m_weapons, NumWeapons);
            buf.Skip(5);
            buf.Write(m_maxWeaponTypeAllowed);
            buf.Skip(178);
            if (p.IsMobile || p.IsDE) buf.Skip(4);
            if (p.IsPS2) buf.Skip(8);
            buf.Write(m_maxStamina);
            buf.Skip(28);
            buf.Write(m_targetableObjects, NumTargetableObjects);
            if (p.IsPC || p.IsXbox) buf.Skip(116);
            if (p.IsMobile || p.IsDE) buf.Skip(144);
            if (p.IsPS2) buf.Skip(16);

            Debug.Assert(buf.Offset == SizeOf<PlayerPed>(prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            // TODO: calculate...?

            GTA3SaveParams p = (GTA3SaveParams) prm;

            if (p.IsPS2JP) return 0x590;
            if (p.IsPS2) return 0x5B0;
            if (p.IsPC) return 0x5F0;
            if (p.IsXbox) return 0x5F4;
            if (p.IsiOS) return 0x614;
            if (p.IsAndroid || p.IsDE) return 0x618;
            throw SizeNotDefined(p);
        }
    }
}