using System;
using System.Diagnostics;
using System.Drawing;
using System.Numerics;

#pragma warning disable CS0618 // Type or member is obsolete
namespace GTASaveData.GTA3
{
    [SaveData]
    public partial class ParticleObject : SaveDataObject
    {
        private Vector3 m_position;

        [Obsolete("Value overridden by the game.")]
        private uint m_nextParticleObjectPointer;

        [Obsolete("Value overridden by the game.")]
        private uint m_prevParticleObjectPointer;

        [Obsolete("Value overridden by the game.")]
        private uint m_particlePointer;

        private uint m_timer;
        private ParticleObjectType m_type;
        private ParticleType m_particleType;
        private byte m_numEffectCycles;
        private byte m_skipFrames;
        private ushort m_frameCounter;

        [Obsolete("Value overridden by the game.")]
        private ParticleObjectState m_state;

        private Vector3 m_target;
        private float m_spread;
        private float m_size;
        private uint m_color;
        private bool m_destroyWhenFar;
        private sbyte m_creationChance;
        private int m_unknown;

        public ParticleObject()
        {
            m_position = new Vector3();
            m_target = new Vector3();
        }

        public Color GetColor()
        {
            uint rgb = Color & (0xFFFFFF00 >> 8);
            uint a = Color & 0xFF;

            return System.Drawing.Color.FromArgb((int) ((a << 24) | rgb));
        }

        public void SetColor(Color c)
        {
            uint argb = (uint) c.ToArgb();

            uint a = argb >> 24;
            uint rgb = argb & (0xFFFFFF00 >> 8);

            Color = (rgb << 8) | a;
        }

        protected override void ReadData(DataBuffer buf, SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            if (!p.IsPS2) buf.Skip(4);
            buf.Skip(48);
            m_position = buf.ReadStruct<Vector3>();
            buf.Skip(4);
            if (!p.IsPS2JP) buf.Skip(8);
            if (p.IsPS2 && !p.IsPS2JP) buf.Skip(24);
            m_nextParticleObjectPointer = buf.ReadUInt32();
            m_prevParticleObjectPointer = buf.ReadUInt32();
            m_particlePointer = buf.ReadUInt32();
            m_timer = buf.ReadUInt32();
            m_type = (ParticleObjectType) buf.ReadInt32();
            m_particleType = (ParticleType) buf.ReadInt32();
            m_numEffectCycles = buf.ReadByte();
            m_skipFrames = buf.ReadByte();
            buf.Align4();
            m_frameCounter = buf.ReadUInt16();
            m_state = (ParticleObjectState) buf.ReadInt16();
            m_target = buf.ReadStruct<Vector3>();
            m_spread = buf.ReadFloat();
            m_size = buf.ReadFloat();
            m_color = buf.ReadUInt32();
            m_destroyWhenFar = buf.ReadBool();
            m_creationChance = buf.ReadSByte();
            buf.Align4();
            if (p.IsPS2) m_unknown = buf.ReadInt32();

            Debug.Assert(buf.Offset == SizeOf<ParticleObject>(prm));
        }

        protected override void WriteData(DataBuffer buf, SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            if (!p.IsPS2) buf.Skip(4);
            buf.Skip(48);
            buf.Write(m_position);
            buf.Skip(4);
            if (!p.IsPS2JP) buf.Skip(8);
            if (p.IsPS2 && !p.IsPS2JP) buf.Skip(24);
            buf.Write(m_nextParticleObjectPointer);
            buf.Write(m_prevParticleObjectPointer);
            buf.Write(m_particlePointer);
            buf.Write(m_timer);
            buf.Write((int) m_type);
            buf.Write((int) m_particleType);
            buf.Write(m_numEffectCycles);
            buf.Write(m_skipFrames);
            buf.Align4();
            buf.Write(m_frameCounter);
            buf.Write((short) m_state);
            buf.Write(m_target);
            buf.Write(m_spread);
            buf.Write(m_size);
            buf.Write(m_color);
            buf.Write(m_destroyWhenFar);
            buf.Write(m_creationChance);
            buf.Align4();
            if (p.IsPS2) buf.Write(m_unknown);

            Debug.Assert(buf.Offset == SizeOf<ParticleObject>(prm));
        }

        protected override int GetSize(SerializationParams prm)
        {
            GTA3SaveParams p = (GTA3SaveParams) prm;

            if (p.IsPS2JP) return 0x80;
            if (p.IsPS2) return 0xA0;

            return 0x88;
        }
    }

    public enum ParticleObjectState
    {
        Initialized,
        UpdateClose,
        UpdateFar,
        Free,
    }

    public enum ParticleObjectType
    {
        PavementSteam,
        PavementSteamSlowMotion,
        WallSteam,
        WallSteamSlowMotion,
        DarkSmoke,
        FireHydrant,
        CarWaterSplash,
        PedWaterSplash,
        SplashesAround,
        SmallFire,
        BigFire,
        DryIce,
        DryIceSlowMotion,
        FireTrail,
        SmokeTrail,
        FireballAndSmoke,
        RocketTrail,
        ExplosionOnce,
        CatalinasGunFlash,
        CatalinasShotgunFlash
    }
}
#pragma warning restore CS0618 // Type or member is obsolete
