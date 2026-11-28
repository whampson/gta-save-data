using System.Diagnostics;
using GTASaveData.Types;

namespace GTASaveData.VC
{
    [SaveData]
    public partial class PhysicalObject : Entity
    {
        private short m_modelIndex;
        private int m_handle;
        private float m_uprootLimit;

        [SaveDataCompare(nameof(Matrix.Compress))]
        private Matrix m_objectMatrix;

        private ObjectCreatedBy m_createdBy;
        private bool m_isPickup;
        private bool m_isPickupInShop;
        private bool m_isPickupOutOfStock;
        private bool m_isGlassCracked;
        private bool m_isGlassBroken;
        private bool m_hasBeenDamaged;
        private bool m_useCarColors;
        private short m_costValue;
        private byte m_bonusValue;
        private float m_collisionDamageMultiplier;
        private byte m_collisionDamageEffect;
        private byte m_specialCollisionResponseCases;
        private uint m_endOfLifeTime;

        private Matrix ObjectMatrix
        {
            get { return m_objectMatrix; }
            set { m_objectMatrix = value; OnPropertyChanged(); }
        }

        public PhysicalObject()
        {
            m_objectMatrix = Matrix.Identity;
            EntityType = EntityType.Object;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            m_modelIndex = buf.ReadInt16();
            m_handle = buf.ReadInt32();
            Matrix = buf.ReadStruct<CompressedMatrix>().Decompress();
            if ((p.IsPS2 && p.IsJapanese) || !p.IsPS2) buf.Skip(4);
            m_uprootLimit = buf.ReadFloat();
            m_objectMatrix = buf.ReadStruct<CompressedMatrix>().Decompress();
            if ((p.IsPS2 && p.IsJapanese) || !p.IsPS2) buf.Skip(4);
            m_createdBy = (ObjectCreatedBy) buf.ReadByte();
            m_isPickup = buf.ReadBool();
            m_isPickupInShop = buf.ReadBool();
            m_isPickupOutOfStock = buf.ReadBool();
            m_isGlassCracked = buf.ReadBool();
            m_isGlassBroken = buf.ReadBool();
            m_hasBeenDamaged = buf.ReadBool();
            m_useCarColors = buf.ReadBool();
            m_costValue = buf.ReadInt16();
            m_bonusValue = buf.ReadByte();
            buf.Skip(1);
            m_collisionDamageMultiplier = buf.ReadFloat();
            m_collisionDamageEffect = buf.ReadByte();
            m_specialCollisionResponseCases = buf.ReadByte();
            m_endOfLifeTime = buf.ReadUInt32();
            LoadEntityFlags(buf, prm);
            Debug.Assert(buf.Offset == SizeOf<PhysicalObject>(prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            buf.Write(m_modelIndex);
            buf.Write(m_handle);
            buf.Write(Matrix.Compress());
            if ((p.IsPS2 && p.IsJapanese) || !p.IsPS2) buf.Skip(4);
            buf.Write(m_uprootLimit);
            buf.Write(m_objectMatrix.Compress());
            if ((p.IsPS2 && p.IsJapanese) || !p.IsPS2) buf.Skip(4);
            buf.Write((byte) m_createdBy);
            buf.Write(m_isPickup);
            buf.Write(m_isPickupInShop);
            buf.Write(m_isPickupOutOfStock);
            buf.Write(m_isGlassCracked);
            buf.Write(m_isGlassBroken);
            buf.Write(m_hasBeenDamaged);
            buf.Write(m_useCarColors);
            buf.Write(m_costValue);
            buf.Write(m_bonusValue);
            buf.Skip(1);
            buf.Write(m_collisionDamageMultiplier);
            buf.Write(m_collisionDamageEffect);
            buf.Write(m_specialCollisionResponseCases);
            buf.Write(m_endOfLifeTime);
            SaveEntityFlags(buf, prm);
            Debug.Assert(buf.Offset == SizeOf<PhysicalObject>(prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            var p = (VCSaveParams) prm;

            if (p.IsPS2 && !p.IsJapanese) return 0x50;
            if (p.IsiOS) return 0x56;
            return 0x58;
        }
    }

    public enum ObjectCreatedBy
    {
        Unknown,
        Game,
        Mission,
        Temp,
        Cutscene
    }
}
