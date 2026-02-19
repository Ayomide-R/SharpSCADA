using System;
using DataService;

namespace SharpSCADA.ConsoleTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Initializing SharpSCADA Core Smoke Test...");
            try
            {
                var cache = new ByteCacheReader(1024);
                Console.WriteLine($"ByteCacheReader created successfully. Size: {cache.Size}");
                
                // Test Write/Read
                var address = new DeviceAddress();
                address.CacheIndex = 0;
                address.Bit = 0;
                address.DataSize = 4;
                address.VarType = DataType.INT;

                int testValue = 12345;
                cache.WriteInt32(address, testValue);
                var result = cache.ReadInt32(address);
                
                if (result.Value == testValue)
                {
                    Console.WriteLine($"SUCCESS: Wrote {testValue}, Read {result.Value}");
                }
                else
                {
                    Console.WriteLine($"FAILURE: Wrote {testValue}, Read {result.Value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }
    }
}
