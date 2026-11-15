using GTASaveData;
using System;
using System.Collections.Generic;

namespace TestApp
{
    public class FileLayoutListEventArgs : EventArgs
    {
        public IEnumerable<FileLayout> FileLayouts { get; }

        public FileLayoutListEventArgs(IEnumerable<FileLayout> fileLayouts)
        {
            FileLayouts = fileLayouts;
        }
    }
}
