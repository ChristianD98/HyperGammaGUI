using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string path = args[0];

        if (!File.Exists(path))
        {
            Console.WriteLine($"File not found: {path}");
            return;
        }

        using (var reader = new BinaryReader(File.OpenRead(path)))
        {
            // Read header (once)
            ushort header = reader.ReadUInt16();
            Console.WriteLine($"Header: 0x{header:X4}");

            // Read events until end of file
            while (reader.BaseStream.Position + 18 <= reader.BaseStream.Length)
            {
                ushort board = reader.ReadUInt16();
                ushort channel = reader.ReadUInt16();
                ulong timestamp = reader.ReadUInt64();
                ushort energy = reader.ReadUInt16();
                uint padding = reader.ReadUInt32();       // discard or use if needed

                Console.WriteLine($"Board={board}, Channel={channel}, Timestamp={timestamp}, Energy={energy}");
            }
        }
    }
}