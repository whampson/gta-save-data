using GTASaveData.Interfaces;
using System;
using System.Diagnostics;
using System.IO;

namespace GTASaveData
{
    /// <summary>
    /// Represents the saved state of a <i>Grand Theft Auto</i> game.
    /// </summary>
    public abstract class SaveFile : SaveDataObject, ISaveFile
    {
        protected const int MaxFileSize = 0x200000;

        /// <summary>
        /// The <i>Grand Theft Auto</i> game this save belongs to.
        /// </summary>
        public abstract Game Game { get; }

        /// <summary>
        /// The file layout used to read and write this save.
        /// </summary>
        public abstract FileLayout FileLayout { get; set; }

        /// <summary>
        /// Saves all data to a file.
        /// </summary>
        /// <param name="path">The path to the file to write.</param>
        /// <returns>The number of bytes written.</returns>
        public abstract int Save(string path);

        /// <summary>
        /// Serializes all data to a buffer.
        /// </summary>
        /// <param name="buf">The output buffer.</param>
        /// <returns>The number of bytes written.</returns>
        public abstract int Serialize(out byte[] buf);

        /// <summary>
        /// Attempts to determine the file layout of the file at the given path.
        /// </summary>
        /// <typeparam name="T">The concrete save file type.</typeparam>
        /// <param name="path">The path to the file.</param>
        /// <param name="t">The detected file layout.</param>
        /// <returns><c>true</c> if a layout was detected; otherwise, <c>false</c>.</returns>
        public static bool TryDetectFileLayout<T>(string path, out FileLayout t) where T : SaveFile, new()
        {
            if (path == null) throw new ArgumentNullException(nameof(path));

            try
            {
                byte[] data = ReadBytesFromFile(path);
                return new T().DetectFileLayout(data, out t);
            }
            catch (Exception ex)
            {
                if (!(ex is InvalidDataException ||
                      ex is SerializationException ||
                      ex is DirectoryNotFoundException))
                {
                    throw;
                }
            }

            t = FileLayout.Default;
            return false;
        }

        /// <summary>
        /// Attempts to determine the file layout from the provided data.
        /// </summary>
        /// <typeparam name="T">The concrete save file type.</typeparam>
        /// <param name="buf">The file data.</param>
        /// <param name="t">The detected file layout.</param>
        /// <returns><c>true</c> if a layout was detected; otherwise, <c>false</c>.</returns>
        public static bool TryDetectFileLayout<T>(byte[] buf, out FileLayout t) where T : SaveFile, new()
        {
            if (buf == null) throw new ArgumentNullException(nameof(buf));

            try
            {
                return new T().DetectFileLayout(buf, out t);
            }
            catch (Exception ex)
            {
                if (!(ex is InvalidDataException || ex is SerializationException))
                {
                    throw;
                }
            }

            t = FileLayout.Default;
            return false;
        }

        /// <summary>
        /// Reads the bytes from a file, validating the path and size.
        /// </summary>
        protected static byte[] ReadBytesFromFile(string path)
        {
            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            if (!File.Exists(path))
            {
                throw new DirectoryNotFoundException(string.Format(Strings.Error_PathNotFound, path));
            }

            FileInfo info = new FileInfo(path);
            if (info.Length > MaxFileSize)
            {
                throw new InvalidDataException(Strings.Error_InvalidData_FileTooLarge);
            }

            return File.ReadAllBytes(path);
        }

        /// <summary>
        /// Attempts to determine the file layout from the data provided. This function is not meant to be called directly.
        /// </summary>
        protected abstract bool DetectFileLayout(byte[] buf, out FileLayout t);
    }

    /// <summary>
    /// Represents the saved state of a <i>Grand Theft Auto</i> game that uses a
    /// specific set of serialization parameters.
    /// </summary>
    public abstract class SaveFile<TSelf, P> : SaveFile
        where TSelf : SaveFile<TSelf, P>, new()
        where P : SerializationParams, ISaveFileParams<P>, new()
    {
        private Game m_game;
        private P m_params;


        /// <summary>
        /// The <i>Grand Theft Auto</i> game this save belongs to.
        /// </summary>
        public override Game Game => m_game;

        /// <summary>
        /// The file layout used to read and write this save.
        /// </summary>
        /// <remarks>
        /// Setting this property has the side effect of replacing the entire
        /// <see cref="Params"/> object with the defaults for the given layout,
        /// discarding any custom values (such as <see cref="SerializationParams.BigEndian"/>
        /// or <see cref="SerializationParams.PaddingBytes"/>). To use a custom file
        /// layout, assign a parameters object directly via <see cref="Params"/> instead.
        /// </remarks>
        public override FileLayout FileLayout
        {
            get { return Params.FileLayout; }
            set
            {
                Params = P.GetDefaults(value)
                    ?? throw new InvalidDataException(string.Format(Strings.Error_InvalidData_InvalidFileLayout, value));
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// The serialization parameters used to read and write this save.
        /// </summary>
        public P Params
        {
            get { return m_params; }
            set { m_params = value ?? new P(); OnPropertyChanged(); }
        }

        protected SaveFile(Game game) : this(game, new P()) { }

        protected SaveFile(Game game, P param)
        {
            m_game = game;
            m_params = param;
        }

        private int DoLoad(string path)
        {
            OnFileLoading(path);
            byte[] buf = ReadBytesFromFile(path);
            int bytesRead = Serializer.Read(this, buf, Params);
            OnFileLoad(path);

            return bytesRead;
        }

        protected static TSelf Load(string path, P param, out int bytesRead)
        {
            TSelf save = new TSelf()
            {
                Params = param ?? throw new ArgumentNullException(nameof(param))
            };

            bytesRead = save.DoLoad(path);
            return save;
        }

        protected static bool TryLoad(string path, P param, out TSelf saveData)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));

            try
            {
                saveData = Load(path, param, out _);
                return true;
            }
            catch (Exception ex)
            {
                if (!(ex is InvalidDataException ||
                      ex is SerializationException ||
                      ex is DirectoryNotFoundException))
                {
                    throw;
                }
            }

            saveData = null;
            return false;
        }

        /// <summary>
        /// Deserializes a save file from the provided data using the specified
        /// serialization parameters.
        /// </summary>
        /// <param name="buf">The buffer containing the serialized data.</param>
        /// <param name="param">The serialization parameters to use.</param>
        /// <returns>The deserialized save file.</returns>
        /// <remarks>
        /// Fires the <see cref="OnReading"/> callback during deserialization, and
        /// raises <c>PropertyChanged</c> as the save's properties are populated.
        /// </remarks>
        public static TSelf Deserialize(byte[] buf, P param)
        {
            if (buf == null) throw new ArgumentNullException(nameof(buf));
            if (param == null) throw new ArgumentNullException(nameof(param));

            TSelf save = new TSelf { Params = param };
            Serializer.Read(save, buf, param);

            return save;
        }

        /// <summary>
        /// Attempts to deserialize a save file from the provided data, returning
        /// <c>false</c> if the data is invalid.
        /// </summary>
        /// <param name="buf">The buffer containing the serialized data.</param>
        /// <param name="param">The serialization parameters to use.</param>
        /// <param name="saveData">The deserialized save file.</param>
        /// <returns><c>true</c> if the data was deserialized successfully; otherwise, <c>false</c>.</returns>
        /// <remarks>
        /// Fires the <see cref="OnReading"/> callback during deserialization, and
        /// raises <c>PropertyChanged</c> as the save's properties are populated.
        /// </remarks>
        public static bool TryDeserialize(byte[] buf, P param, out TSelf saveData)
        {
            if (buf == null) throw new ArgumentNullException(nameof(buf));

            try
            {
                saveData = Deserialize(buf, param);
                return true;
            }
            catch (Exception ex)
            {
                if (!(ex is InvalidDataException || ex is SerializationException))
                {
                    throw;
                }
            }

            saveData = null;
            return false;
        }

        /// <summary>
        /// Loads a save file from disk, detecting the file layout from the file
        /// contents when <paramref name="t"/> is <see cref="FileLayout.Default"/>.
        /// </summary>
        /// <param name="path">The path to the file.</param>
        /// <param name="t">The file layout to use, or <see cref="FileLayout.Default"/>
        /// to detect the layout from the file contents.</param>
        /// <returns>The loaded save file.</returns>
        /// <remarks>
        /// Fires the <see cref="OnFileLoading"/> and <see cref="OnFileLoad"/>
        /// callbacks before and after the data is read from disk, the
        /// <see cref="OnReading"/> callback during deserialization, and raises
        /// <c>PropertyChanged</c> as the save's properties are populated.
        /// </remarks>
        public static TSelf Load(string path, FileLayout t)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));

            if (t == FileLayout.Default)
            {
                if (!TryDetectFileLayout<TSelf>(path, out t))
                {
                    throw new InvalidDataException(Strings.Error_InvalidData_UnableToDetectFileLayout);
                }
            }

            P param = P.GetDefaults(t)
                ?? throw new InvalidDataException(string.Format(Strings.Error_InvalidData_InvalidFileLayout, t));

            return Load(path, param, out _);
        }

        /// <summary>
        /// Attempts to load a save file from disk, returning <c>false</c> if the
        /// data is invalid. The file layout is detected from the file contents
        /// when <paramref name="t"/> is <see cref="FileLayout.Default"/>.
        /// </summary>
        /// <param name="path">The path to the file.</param>
        /// <param name="t">The file layout to use, or <see cref="FileLayout.Default"/>
        /// to detect the layout from the file contents.</param>
        /// <param name="saveData">The loaded save file.</param>
        /// <returns><c>true</c> if the file was loaded successfully; otherwise, <c>false</c>.</returns>
        /// <remarks>
        /// Fires the <see cref="OnFileLoading"/> and <see cref="OnFileLoad"/>
        /// callbacks before and after the data is read from disk, the
        /// <see cref="OnReading"/> callback during deserialization, and raises
        /// <c>PropertyChanged</c> as the save's properties are populated.
        /// </remarks>
        public static bool TryLoad(string path, FileLayout t, out TSelf saveData)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));

            if (t == FileLayout.Default)
            {
                if (!TryDetectFileLayout<TSelf>(path, out t))
                {
                    throw new InvalidDataException(Strings.Error_InvalidData_UnableToDetectFileLayout);
                }
            }

            P param = P.GetDefaults(t)
                ?? throw new InvalidDataException(string.Format(Strings.Error_InvalidData_InvalidFileLayout, t));

            return TryLoad(path, param, out saveData);
        }

        /// <summary>
        /// Loads a save file from disk, detecting the file layout from the file
        /// contents.
        /// </summary>
        /// <param name="path">The path to the file.</param>
        /// <returns>The loaded save file.</returns>
        /// <remarks>
        /// Fires the <see cref="OnFileLoading"/> and <see cref="OnFileLoad"/>
        /// callbacks before and after the data is read from disk, the
        /// <see cref="OnReading"/> callback during deserialization, and raises
        /// <c>PropertyChanged</c> as the save's properties are populated.
        /// </remarks>
        public static TSelf Load(string path)
        {
            return Load(path, FileLayout.Default);
        }

        /// <summary>
        /// Attempts to load a save file from disk, detecting the file layout from
        /// the file contents, and returning <c>false</c> if the data is invalid.
        /// </summary>
        /// <param name="path">The path to the file.</param>
        /// <param name="saveData">The loaded save file.</param>
        /// <returns><c>true</c> if the file was loaded successfully; otherwise, <c>false</c>.</returns>
        /// <remarks>
        /// Fires the <see cref="OnFileLoading"/> and <see cref="OnFileLoad"/>
        /// callbacks before and after the data is read from disk, the
        /// <see cref="OnReading"/> callback during deserialization, and raises
        /// <c>PropertyChanged</c> as the save's properties are populated.
        /// </remarks>
        public static bool TryLoad(string path, out TSelf saveData)
        {
            return TryLoad(path, FileLayout.Default, out saveData);
        }

        /// <summary>
        /// Attempts to determine the file layout of the file at the given path.
        /// </summary>
        /// <param name="path">The path to the file.</param>
        /// <param name="t">The detected file layout.</param>
        public static bool TryDetectFileLayout(string path, out FileLayout t)
        {
            return TryDetectFileLayout<TSelf>(path, out t);
        }

        /// <summary>
        /// Attempts to determine the file layout from the provided data.
        /// </summary>
        /// <param name="buf">The file data.</param>
        /// <param name="t">The detected file layout.</param>
        public static bool TryDetectFileLayout(byte[] buf, out FileLayout t)
        {
            return TryDetectFileLayout<TSelf>(buf, out t);
        }


        /// <summary>
        /// Saves all data to a file.
        /// </summary>
        /// <param name="path">The path to the file to write.</param>
        /// <returns>The number of bytes written.</returns>
        /// <remarks>
        /// Fires the <see cref="OnFileSaving"/> and <see cref="OnFileSave"/>
        /// callbacks before and after the data is written to disk, the
        /// <see cref="OnWriting"/> callback during serialization, and raises
        /// <c>PropertyChanged</c> as the save's parameters are set.
        /// </remarks>
        public override int Save(string path)
        {
            OnFileSaving(path);
            int bytesWritten = Serialize(out byte[] data);
            File.WriteAllBytes(path, data);
            OnFileSave(path);

            return bytesWritten;
        }

        /// <summary>
        /// Serializes all data to a buffer.
        /// </summary>
        /// <param name="buf">The output buffer.</param>
        /// <returns>The number of bytes written.</returns>
        /// <remarks>
        /// Fires the <see cref="OnWriting"/> callback during serialization, and
        /// raises <c>PropertyChanged</c> as the save's parameters are set.
        /// </remarks>
        public override int Serialize(out byte[] buf)
        {
            return Serializer.Write(this, Params, out buf);
        }

        protected override void OnReading(SerializationParams p)
        {
            Params = (P) p;
            base.OnReading(p);
        }

        protected override void OnWriting(SerializationParams p)
        {
            Params = (P) p;
            base.OnWriting(p);
        }

        protected override void ReadData(DataBuffer buf, SerializationParams p)
        {
            int mark = buf.Position;

            Load(buf);

            int bytesRead = buf.Position - mark;
            Debug.WriteLine($"Load successful! {bytesRead} total bytes read");
        }

        protected override void WriteData(DataBuffer buf, SerializationParams p)
        {
            int mark = buf.Position;

            Save(buf);

            int bytesWritten = buf.Position - mark;
            Debug.WriteLine($"Save successful! {bytesWritten} total bytes written");
        }

        /// <summary>
        /// Deserializes all data from the buffer. This function is not meant to be called directly.
        /// </summary>
        protected abstract void Load(DataBuffer buf);

        /// <summary>
        /// Serializes all data to the buffer. This function is not meant to be called directly.
        /// </summary>
        protected abstract void Save(DataBuffer buf);

        /// <summary>
        /// Called immediately before file data is loaded into memory and deserialized.
        /// </summary>
        protected virtual void OnFileLoading(string path) { }

        /// <summary>
        /// Called immediately after file data is loaded into memory and deserialized.
        /// </summary>
        protected virtual void OnFileLoad(string path) { }

        /// <summary>
        /// Called immediately before file data is serialized and written to disk.
        /// </summary>
        protected virtual void OnFileSaving(string path) { }

        /// <summary>
        /// Called immediately after file data is serialized and written to disk.
        /// </summary>
        protected virtual void OnFileSave(string path) { }
    }
}
