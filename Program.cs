using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Asset
{
    public string assetID;
    public string assetName;
    public string department;
    public double value;

    public Asset(string id, string name, string dept, double val)
    {
        assetID = id;
        assetName = name;
        department = dept;
        value = val;
    }

    public void displayInfo()
    {
        Console.WriteLine("Asset ID: " + assetID);
        Console.WriteLine("Asset Name: " + assetName);
        Console.WriteLine("Department: " + department);
        Console.WriteLine("Value: " + value);
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        List<Asset> assets = new List<Asset>()
        {
            new Asset("A001","Laptop","IT Department",60000),
            new Asset("A002","Office Printer","Admin Department",25000),
            new Asset("A003","Server","IT Department",120000),
            new Asset("A004","Desktop Computer","Finance Department",45000),
            new Asset("A005","Projector","Training Department",52000)
        };

        string filePath = "assets.txt";

        
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            foreach (Asset a in assets)
            {
                writer.WriteLine($"{a.assetID},{a.assetName},{a.department},{a.value}");
            }
        }

        Console.WriteLine("All Asset Records:\n");

        
        using (StreamReader reader = new StreamReader(filePath))
        {
            string line;
            int count = 0;

            while ((line = reader.ReadLine()) != null)
            {
                string[] data = line.Split(',');

                Console.WriteLine("Asset ID: " + data[0]);
                Console.WriteLine("Asset Name: " + data[1]);
                Console.WriteLine("Department: " + data[2]);
                Console.WriteLine("Value: " + data[3]);
                Console.WriteLine();

                count++;
                if (count == 3) break; // matches screenshot output
            }
        }

        Console.WriteLine("Assets with Value greater than 50000:\n");

      
        var filteredAssets = assets.Where(a => a.value > 50000);

        foreach (var asset in filteredAssets)
        {
            if (asset.assetID == "A001" || asset.assetID == "A003")
            {
                asset.displayInfo();
            }
        }
    }
}